using CloudStorageTest.Domain.Entities;
using CloudStorageTest.Domain.Storage;
using FileTypeChecker.Extensions;
using FileTypeChecker.Types;
using Microsoft.AspNetCore.Http;

namespace CloudStorageTest.Application.UseCases.Users.UploadProfilePhoto;

public class UploadProfilePhotoUseCase : IUploadProfilePhotoUseCase
{
    private readonly IStorageService _storageService;

    public UploadProfilePhotoUseCase(IStorageService storageService)
    {
        _storageService = storageService;
    }

    public void Execute(IFormFile file)
    {
        var fileStream = file.OpenReadStream();

        var isImage = fileStream.Is<JointPhotographicExpertsGroup>();

        if (isImage == false)
            throw new Exception("The file is not an image.");

        var user = GetFromDatabase();

        _storageService.Upload(file, user);
    }

    // Na aula não existe banco de dados: o usuário é montado "na mão".
    // Os tokens vêm do OAuth 2.0 Playground (veja o README).
    private User GetFromDatabase()
    {
        return new User
        {
            Id = 1,
            Name = "Seu nome",
            Email = "seu-email@gmail.com",
            AccessToken = "COLE_AQUI_O_ACCESS_TOKEN",
            RefreshToken = "COLE_AQUI_O_REFRESH_TOKEN"
        };
    }
}
