using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorAutomovi
{
    public class Automovil
    {
        private string _marca;
        private bool _motorEncendido;
        private int _velocidadActual;
        private bool _cajaAutomatica;
        private bool _modoCrucero;


        public Automovil(string marca, bool cajaAutomatica)
        {
            Marca = marca;
            CajaAutomatica = cajaAutomatica;

            MotorEncendido = false;
            VelocidadActual = 0;
            ModoCrucero = false;
        }



        public string Marca
        {
            get { return _marca; }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _marca = value;
                }
                else
                {
                    _marca = "Generico";
                }
            }
        }


        public bool MotorEncendido
        {
            get { return _motorEncendido; }

            set
            {
                _motorEncendido = value;
            }
        }


        public int VelocidadActual
        {
            get { return _velocidadActual; }

            set
            {
                int velocidadMaxima;

                if (CajaAutomatica)
                {
                    velocidadMaxima = 220;
                }
                else
                {
                    velocidadMaxima = 180;
                }

                if (value < 0)
                {
                    _velocidadActual = 0;
                }
                else if (value > velocidadMaxima)
                {
                    _velocidadActual = velocidadMaxima;
                }
                else
                {
                    _velocidadActual = value;
                }
            }
        }


        public bool CajaAutomatica
        {
            get { return _cajaAutomatica; }

            set
            {
                _cajaAutomatica = value;
            }
        }


        public bool ModoCrucero
        {
            get { return _modoCrucero; }

            set
            {
                _modoCrucero = value;
            }
        }

        public string Identificador
        {
            get
            {
                string marcaCorta;

                if (Marca.Length >= 3)
                {
                    marcaCorta = Marca.Substring(0, 3);
                }
                else
                {
                    marcaCorta = Marca;
                }

                string tipoCaja;

                if (CajaAutomatica)
                {
                    tipoCaja = "AUTO";
                }
                else
                {
                    tipoCaja = "MAN";
                }

                return $"{marcaCorta.ToUpper()}-{tipoCaja}-{DateTime.Now.Year}";
            }
        }


        public string EncenderApagar()
        {
            MotorEncendido = !MotorEncendido;

            if (!MotorEncendido)
            {
                VelocidadActual = 0;
                ModoCrucero = false;
                return "El motor se ha apagado.";
            }
            return "El motor se ha encendido.";
        }

        public string Acelerar()
        {
            return Acelerar(10);
        }
        public string Acelerar(int kilometrosPorHora)
        {
            if (!MotorEncendido)
            {
                return "El motor está apagado";
            }

            VelocidadActual = _velocidadActual + kilometrosPorHora;
            return $"Velocidad actual: {VelocidadActual} km/h";
        }
        public string Frenar()
        {
            if (!MotorEncendido)
            {
                return "El motor está apagado";
            }

            VelocidadActual = 0;
            ModoCrucero = false;
            return "Freno completo aplicado.";
        }
        public string Frenar(int kilometrosPorHora)
        {
            if (!MotorEncendido)
            {
                return "El motor está apagado";
            }

            VelocidadActual = _velocidadActual - kilometrosPorHora;
            ModoCrucero = false;
            return $"Velocidad reducida. Actual: {VelocidadActual} km/h";
        }
        public string ActivarCrucero()
        {
            if (VelocidadActual > 60)
            {
                ModoCrucero = true;
                return "Modo crucero activo.";
            }
            else
            {
                return "Debe superar los 60 km/h";
            }
        }
    }
}

