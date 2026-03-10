namespace QebeleEShop.Application.CQRS.Categories.Handler.CommandHandlers
{
    public class CreateCategoryCommandHandlerBase
    {

        public async Task<void> GetCategoriesAsync() => await _unitOfWork.CategoryRepository.GetAllAsync();
    }
}