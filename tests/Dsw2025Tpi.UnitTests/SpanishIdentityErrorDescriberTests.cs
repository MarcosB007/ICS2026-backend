namespace Dsw2025Tpi.UnitTests;

public class SpanishIdentityErrorDescriberTests
{
    private readonly SpanishIdentityErrorDescriber _describer = new();

    [Theory]
    [InlineData("ana!", "El usuario 'ana!' no es válido, solo puede contener letras o dígitos.")]
    [InlineData(null, "El usuario '' no es válido, solo puede contener letras o dígitos.")]
    public void InvalidUserName_ReturnsSpanishError(string? userName, string expectedDescription)
    {
        var error = _describer.InvalidUserName(userName);

        Assert.Equal(nameof(SpanishIdentityErrorDescriber.InvalidUserName), error.Code);
        Assert.Equal(expectedDescription, error.Description);
    }

    [Theory]
    [InlineData("correo-invalido", "El email 'correo-invalido' no es válido.")]
    [InlineData(null, "El email '' no es válido.")]
    public void InvalidEmail_ReturnsSpanishError(string? email, string expectedDescription)
    {
        var error = _describer.InvalidEmail(email);

        Assert.Equal(nameof(SpanishIdentityErrorDescriber.InvalidEmail), error.Code);
        Assert.Equal(expectedDescription, error.Description);
    }

    [Theory]
    [InlineData("ana", "El usuario 'ana' ya está en uso.")]
    [InlineData(null, "El usuario '' ya está en uso.")]
    public void DuplicateUserName_ReturnsSpanishError(string? userName, string expectedDescription)
    {
        var error = _describer.DuplicateUserName(userName);

        Assert.Equal(nameof(SpanishIdentityErrorDescriber.DuplicateUserName), error.Code);
        Assert.Equal(expectedDescription, error.Description);
    }
}
