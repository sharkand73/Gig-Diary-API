namespace ApiLambda.DependencyInjection;

public interface ISecretsStore
{
    Task<string> GetSecretAsync(string secretName);
}