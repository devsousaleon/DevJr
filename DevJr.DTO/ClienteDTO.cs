using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DevJr.DTO
{
    public class ClienteDTO : INotifyPropertyChanged
    {
        public string _nome { get; set; }
        public string Nome
        {
            get => _nome;
            set
            {
                if (_nome != value)
                {
                    _nome = value;
                    OnPropertyChanged();
                }
            }
        }

        public string _cpfcnpj { get; set; }
        public string CPFCNPJ
        {
            get => _cpfcnpj;
            set
            {
                if (_cpfcnpj != value)
                {
                    _cpfcnpj = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime? DataNascimento { get; set; }
        public string _cep { get; set; }
        public string CEP
        {
            get => _cep;
            set
            {
                if (_cep != value)
                {
                    _cep = value;
                    OnPropertyChanged();
                }
            }
        }

        public string _endereco { get; set; } = null;
        public string Endereco
        {
            get => _endereco;
            set
            {
                if (_endereco != value)
                {
                    _endereco = value;
                    OnPropertyChanged();
                }
            }
        }
        public string _numero { get; set; } = null;
        public string Numero
        {
            get => _numero;
            set
            {
                if (_numero != value)
                {
                    _numero = value;
                    OnPropertyChanged();
                }
            }
        }

        public string _complemento { get; set; } = null;
        public string Complemento
        {
            get => _complemento;
            set
            {
                if (_complemento != value)
                {
                    _complemento = value;
                    OnPropertyChanged();
                }
            }
        }
        public string _bairro { get; set; } = null;
        public string Bairro
        {
            get => _bairro;
            set
            {
                if (_bairro != value)
                {
                    _bairro = value;
                    OnPropertyChanged();
                }
            }
        }

        public int? IdCidade { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
