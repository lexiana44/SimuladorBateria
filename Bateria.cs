using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorBateria
{
    public class Bateria
    {

        private int _porcentajeCarga;
        private int _saludBateria;
        private bool _conectadoCargador;
        private bool _modoAhorroEnergia;
        private int _cargaAcumulada;

        public Bateria()
        {
            PorcentajeCarga = 100;
            SaludBateria = 100;

            ConectadoCargador = false;
            ModoAhorroEnergia = false;

            _cargaAcumulada = 0;
        }

        public int PorcentajeCarga
        {
            get { return _porcentajeCarga; }

            set
            {
                if (value < 0)
                {
                    _porcentajeCarga = 0;
                }
                else if (value > SaludBateria)
                {
                    _porcentajeCarga = SaludBateria;
                }
                else
                {
                    _porcentajeCarga = value;
                }
            }
        }

        public int SaludBateria
        {
            get { return _saludBateria; }

            set
            {
                if (value < 0)
                {
                    _saludBateria = 0;
                }
                else if (value > 100)
                {
                    _saludBateria = 100;
                }
                else
                {
                    _saludBateria = value;
                }
            }
        }

        public bool ConectadoCargador
        {
            get { return _conectadoCargador; }

            set
            {
                _conectadoCargador = value;
            }
        }


        public bool ModoAhorroEnergia
        {
            get { return _modoAhorroEnergia; }

            set
            {
                _modoAhorroEnergia = value;
            }
        }

        public string EstadoTexto
        {
            get
            {
                if (ConectadoCargador)
                {
                    return $"CARGANDO - BATERIA: {PorcentajeCarga}%";
                }
                else
                {
                    return $"BATERIA: {PorcentajeCarga}%";
                }
            }
        }

        public string AlternarCargador()
        {
            ConectadoCargador = !ConectadoCargador;

            if (ConectadoCargador)
            {
                return "Cargador conectado";
            }
            else
            {
                return "Cargador desconectado";
            }
        }

        public string ConsumirEnergia() => ConsumirEnergia(1);


        public string ConsumirEnergia(int porcentaje)
        {
            if (ModoAhorroEnergia)
            {
                porcentaje = porcentaje / 2;
            }

            PorcentajeCarga -= porcentaje;

            if (PorcentajeCarga < 20)
            {
                ModoAhorroEnergia = true;
            }

            if (PorcentajeCarga > 50)
            {
                ModoAhorroEnergia = false;
            }

            return $"Bateria restante: {PorcentajeCarga}%";
        }

        public string CicloDeCarga()
        {
            if (!ConectadoCargador)
            {
                return "Conecte el cargador";
            }

            if (PorcentajeCarga < SaludBateria)
            {
                PorcentajeCarga += 1;

                _cargaAcumulada += 1;
            }

            if (_cargaAcumulada >= 100)
            {
                SaludBateria -= 1;

                _cargaAcumulada = 0;
            }

            if (PorcentajeCarga > 50)
            {
                ModoAhorroEnergia = false;
            }

            return $"Carga actual: {PorcentajeCarga}%";
        }
    }
}