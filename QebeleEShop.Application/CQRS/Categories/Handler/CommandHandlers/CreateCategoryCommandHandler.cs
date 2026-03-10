using MediatR;
using QebeleEShop.Application.CQRS.Categories.Command.Request;
using QebeleEShop.Application.CQRS.Categories.Command.Response;
using QebeleEShop.Common.GlobalResponse;
using QebeleEShop.Domain.Entities;
using QebeleEShop.Repository.Common;

namespace QebeleEShop.Application.CQRS.Categories.Handler.CommandHandlers;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommandRequest, ResponseModel<CreateCategoryCommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseModel<CreateCategoryCommandResponse>> Handle(CreateCategoryCommandRequest request, CancellationToken cancellationToken)
    {
        // Duplicate check (Eyni adda kateqoriya yoxlaması)
        var categories = await unitOfWork.CategoryRepository.GetAllAsync();
        if (categories.Any(x => x.Name.ToLower() == request.Name.ToLower()))
        {
            throw new BadRequestException("Bu adda kateqoriya artıq mövcuddur.");
        }

        var category = new Category { Name = request.Name, CreatedDate = DateTime.UtcNow };
        await _unitOfWork.CategoryRepository.AddAsync(category);
        _unitOfWork.Save();

        return new ResponseModel<CreateCategoryCommandResponse>(new CreateCategoryCommandResponse
        {
            Id = category.Id,
            Name = category.Name
        });
    }
}