using System;
using System.Threading.Tasks;
using Windows.Security.Credentials.UI;

namespace DevJr.Sistema
{
    public static class VerificacaoWinHello
    {
        // Esse código foi o que aprendi, esse eu achei na internet pesquisando no google, "how to use windows hello in c# .netframework 4.8 winforms" ou "how to do a biometric login in c# .net framework 4.8", em alguns fóruns e pela indicação do google ia.
        // Esse eu consegui entender a sua funcionalidade e aplicação
        // Ele não aplica apenas a biometria, mas tudo o que estiver configurado no Windows Hello

        public static async Task<bool> WindowsHelloDisponivelAsync()
        {
            var disponibilidade = await UserConsentVerifier.CheckAvailabilityAsync();

            return disponibilidade == UserConsentVerifierAvailability.Available;
        }

        public static async Task<bool> AutenticarComWindowsHelloAsync()
        {
            var resultado = await UserConsentVerifier.RequestVerificationAsync("Confirme sua identidade");

            return resultado == UserConsentVerificationResult.Verified;
        }
    }
}
