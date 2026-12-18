using Microsoft.AspNetCore.Http;

namespace CloudStorageTest.Application.UseCases.Users.UploadProfilePhoto;

public interface IUploadProfilePhotoUseCase
{
    void Execute(IFormFile file);
}
