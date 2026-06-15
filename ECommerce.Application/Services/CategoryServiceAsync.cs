using AutoMapper;
using ECommerce.Application.Dtos;
using ECommerce.Application.Interfaces.Service;
using ECommerce.Application.UnitOfWork;
using ECommerce.Application.Wrappers;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class CategoryServiceAsync : ICategoryServiceAsync
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public CategoryServiceAsync(IUnitOfWork _unitOfWork, IMapper _mapper)
        {
            unitOfWork = _unitOfWork;
            mapper = _mapper;
        }
        public async Task<PagedApiResponse<List<CategoryDto>>> GetPagedReponseAsync(int pageNumber, int pageSize)
        {
            try
            {
                var categories = await unitOfWork.Category.GetPagedReponseAsync(pageNumber, pageSize);
                var categoriesDto = mapper.Map<List<CategoryDto>>(categories);
                var itemsCount = await unitOfWork.Category.GetTotalCountAsync();
                return new PagedApiResponse<List<CategoryDto>>(
                data: categoriesDto,
                pageNumber: pageNumber,
                pageSize: pageSize,
                totalCount: itemsCount
                  );
            }
            catch (Exception ex)
            {
                var emptyList = new List<CategoryDto>();
                return new PagedApiResponse<List<CategoryDto>>(
                    data: emptyList,
                    pageNumber: pageNumber,
                    pageSize: pageSize,
                    totalCount: 0
                );
            }
        }
        public async Task<ApiResponse<CategoryDto>> GetByIdAsync(int id)
        {
            try
            {
                var category = await unitOfWork.Category.GetByIdAsync(id);
                bool found = category != null;
                var categoryDto = mapper.Map<CategoryDto>(category);
               // string apiMessage = found ? "Category retrieved Successfully!!" : "No Category found";
                return new ApiResponse<CategoryDto>( data: categoryDto);
            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryDto>(message: "An unexpected error occurred while retreving Category");
            }
        }
        public async Task<ApiResponse<CategoryDto>> AddAsync(CategoryDto categoryDto)
        {
            try
            {
                if (categoryDto != null)
                {
                    var category = mapper.Map<Category>(categoryDto);
                    await unitOfWork.Category.AddAsync(category);
                    await unitOfWork.SaveAsync();
                    var savedCategoryDto = mapper.Map<CategoryDto>(category);
                    return new ApiResponse<CategoryDto>(data: savedCategoryDto);
                }
                else
                    return new ApiResponse<CategoryDto>(message: "Unable to add a category!!");
            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryDto>(message: "An unexpected error occurred while adding a category ");
            }
        }

        public async Task<ApiResponse<CategoryDto>> DeleteAsync(int id)
        {
            try
            {
                var category = await unitOfWork.Category.GetByIdAsync(id);
                if (category != null)
                {
                    await unitOfWork.Category.DeleteAsync(id);
                    await unitOfWork.SaveAsync();
                    return new ApiResponse<CategoryDto>(data: null);
                }
                else
                    return new ApiResponse<CategoryDto>(message: "Unable to delete that Category!!");

            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryDto>(message: "An unexpected error occurred while deleting that Category");
            }
        }
        public async Task<ApiResponse<CategoryDto>> UpdateAsync(CategoryDto updatedCategory)
        {
            try
            {
                var dbCategory = await unitOfWork.Category.GetByIdAsync(updatedCategory.Id);
                if (dbCategory != null)
                {
                    mapper.Map(updatedCategory, dbCategory);
                    await unitOfWork.Category.UpdateAsync(dbCategory);
                    await unitOfWork.SaveAsync();
                    return new ApiResponse<CategoryDto>(data: updatedCategory);
                }
                else
                    return new ApiResponse<CategoryDto>(message: "Category not found");
            }
            catch (Exception)
            {
                return new ApiResponse<CategoryDto>(message: "An unexpected error occurred while updating that Category");
            }
        }
        public async Task<List<CategoryDto>> GetAllAsync()
        {
            try
            {
                var categories = await unitOfWork.Category.GetAllAsync();
                var categoriesDto = mapper.Map<List<CategoryDto>>(categories);
                return categoriesDto;
            }
            catch (Exception ex)
            {
                var emptyList = new List<CategoryDto>();
                return emptyList;

            }
        }
    }
}
