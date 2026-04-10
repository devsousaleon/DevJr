using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace DevJr.Sistema
{
    //Essa parte é a que pedi pro chatgpt me ajudar.
    //Fui mencionando a ele como gostaria de realizar a tarefa e ele montou isso.

    public class ResultadoBiometria
    {
        public bool Sucesso { get; set; }
        public string MensagemErro { get; set; }
    }

    public static class WinBioHelper
    {
        // Constantes
        private const uint WINBIO_TYPE_FINGERPRINT = 0x00000008u;
        private const uint WINBIO_POOL_SYSTEM = 1; // pool do sistema
        private const uint WINBIO_FLAG_DEFAULT = 0;

        // Struct para WINBIO_UNIT_SCHEMA (usamos CharSet.Unicode)
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WINBIO_UNIT_SCHEMA
        {
            public uint UnitId;
            public uint BiometricFactor;
            public uint SensorSubType;
            public uint Capabilities;
            public IntPtr DeviceInstanceId;   // LPWSTR
            public IntPtr Description;        // LPWSTR
            public IntPtr Manufacturer;       // LPWSTR
            public IntPtr Model;              // LPWSTR
            public IntPtr SerialNumber;       // LPWSTR
            public uint FirmwareVersionMajor;
            public uint FirmwareVersionMinor;
        }

        // Identidade simplificada (apenas para saber se foi identificado; não usada para extrair SID diretamente aqui)
        [StructLayout(LayoutKind.Sequential)]
        private struct WINBIO_IDENTITY_SIMPLE
        {
            public uint Type;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
            public byte[] Value; // contém GUID/parte do SID dependendo do tipo
        }

        // P/Invoke do WBF
        [DllImport("winbio.dll", SetLastError = true)]
        private static extern int WinBioEnumBiometricUnits(
            uint Factor,
            out IntPtr UnitSchemaArray,
            out UIntPtr UnitCount
        );

        [DllImport("winbio.dll", SetLastError = false)]
        private static extern void WinBioFree(IntPtr Address);

        [DllImport("winbio.dll", SetLastError = true)]
        private static extern int WinBioOpenSession(
            uint Factor,
            uint PoolType,
            uint Flags,
            IntPtr UnitArray,
            UIntPtr UnitCount,
            IntPtr DatabaseId,
            out IntPtr SessionHandle
        );

        [DllImport("winbio.dll", SetLastError = true)]
        private static extern int WinBioIdentify(
            IntPtr SessionHandle,
            out uint UnitId,
            out WINBIO_IDENTITY_SIMPLE Identity,
            out uint RejectDetail
        );

        [DllImport("winbio.dll", SetLastError = true)]
        private static extern int WinBioCloseSession(IntPtr SessionHandle);

        // --- Helpers públicos ---

        /// <summary>
        /// Lista unidades biométricas (leitores) disponíveis no sistema.
        /// </summary>
        public static List<string> EnumerarUnidades()
        {
            var list = new List<string>();

            IntPtr arrayPtr = IntPtr.Zero;
            UIntPtr count = UIntPtr.Zero;
            int hr = WinBioEnumBiometricUnits(WINBIO_TYPE_FINGERPRINT, out arrayPtr, out count);

            if (hr != 0 || arrayPtr == IntPtr.Zero || count == UIntPtr.Zero)
            {
                // Nenhuma unidade ou erro (hr pode ser traducido se necessário)
                if (arrayPtr != IntPtr.Zero)
                    WinBioFree(arrayPtr);
                return list;
            }

            try
            {
                var itemSize = Marshal.SizeOf(typeof(WINBIO_UNIT_SCHEMA));
                ulong c = count.ToUInt64();
                for (ulong i = 0; i < c; i++)
                {
                    IntPtr current = new IntPtr(arrayPtr.ToInt64() + (long)(i * (ulong)itemSize));
                    var schema = Marshal.PtrToStructure<WINBIO_UNIT_SCHEMA>(current);

                    string description = Marshal.PtrToStringUni(schema.Description) ?? "Unknown";
                    string deviceId = Marshal.PtrToStringUni(schema.DeviceInstanceId) ?? "Unknown";
                    list.Add($"UnitId={schema.UnitId} - {description} ({deviceId})");
                }
            }
            finally
            {
                WinBioFree(arrayPtr);
            }

            return list;
        }

        /// <summary>
        /// Verifica se existe ao menos um leitor disponível.
        /// </summary>
        public static bool ExisteLeitor()
        {
            var unidades = EnumerarUnidades();
            return unidades.Count > 0;
        }

        /// <summary>
        /// Tenta identificar quem apresentou a amostra (síncrono). Retorna ResultadoBiometria.
        /// </summary>
        public static ResultadoBiometria Identificar()
        {
            IntPtr session = IntPtr.Zero;

            // 1) Abre sessão
            int hr = WinBioOpenSession(
                WINBIO_TYPE_FINGERPRINT,
                WINBIO_POOL_SYSTEM,
                WINBIO_FLAG_DEFAULT,
                IntPtr.Zero,
                UIntPtr.Zero,
                IntPtr.Zero,
                out session
            );

            if (hr != 0)
            {
                return new ResultadoBiometria { Sucesso = false, MensagemErro = TraduzErro(hr, "abrir sessão biométrica") };
            }

            try
            {
                // 2) Chama Identify -> isso vai bloquear até o usuário colocar o dedo ou timeout/cancel
                uint unitId;
                WINBIO_IDENTITY_SIMPLE identity;
                uint rejectDetail;
                hr = WinBioIdentify(session, out unitId, out identity, out rejectDetail);

                if (hr == 0)
                {
                    // Sucesso: a API identificou uma identidade (podemos mostrar UnitId)
                    return new ResultadoBiometria { Sucesso = true, MensagemErro = null };
                }
                else
                {
                    return new ResultadoBiometria { Sucesso = false, MensagemErro = TraduzErro(hr, "identificar biometria") };
                }
            }
            finally
            {
                // 3) Fecha sessão
                WinBioCloseSession(session);
            }
        }

        // --- Mapeamento básico de erros (não exaustivo) ---
        private static string TraduzErro(int hr, string contexto)
        {
            uint code = (uint)hr;
            switch (code)
            {
                case 0x80098000: // WINBIO_E_UNKNOWN_TYPE (exemplo)
                    return $"Erro ao {contexto}: tipo biométrico desconhecido.";
                case 0x80098004: // WINBIO_E_NO_MATCH
                    return $"Falha ao {contexto}: biometria não reconhecida (sem match).";
                case 0x80098005: // WINBIO_E_BAD_CAPTURE
                    return $"Falha ao {contexto}: captura ruim. Peça para reinserir o dedo e tentar de novo.";
                case 0x80098007: // WINBIO_E_UNKNOWN_ID
                    return $"Falha ao {contexto}: identidade desconhecida.";
                case 0x80098008: // WINBIO_E_CANCELED
                    return $"Operação cancelada pelo usuário.";
                case 0x8009800A: // WINBIO_E_BAD_UNIT
                    return $"Falha ao {contexto}: dispositivo biométrico não está pronto.";
                case 0x8009800B: // WINBIO_E_DEVICE_BUSY
                    return $"Falha ao {contexto}: dispositivo biométrico ocupado.";
                default:
                    return $"Falha ao {contexto}. Código HRESULT: 0x{code:X8}";
            }
        }
    }
}