using backUrbanPark.Model;
using backUrbanPark.Model.DTO;
using backUrbanPark.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backUrbanPark.Services;

public class TarifaService
{
     public static decimal CalcularPagameto(int qtdDias, int qtdHoras, int qtdMinutos)
    {
        decimal valorTotal = 0;
        Tarifa tarifaVirgente = TarifaRepository.BuscarVigente();

        // Horas incluidas 1 - 12 // hora_adicional - 6 // PorNoite 35, diaria 50

        if (tarifaVirgente != null)
        {
            // Cálculo de diárias 
            if (qtdDias >= 1)
            {
                valorTotal += tarifaVirgente.ValorDiaria * qtdDias;
            }

            // Minutos adicionais
            if (qtdMinutos >= 15)
            {
                valorTotal += tarifaVirgente.ValorHoraAdicional;
            }

            // Cálculo das horas
            if (qtdHoras >= 1)
            {
                // Valor primeira hora
                valorTotal += tarifaVirgente.ValorInicial;

                // Valor das horas adicionais
                int horasAdicionais = qtdHoras - 1;
                
                valorTotal += tarifaVirgente.ValorHoraAdicional * horasAdicionais;
            }
        }

        return valorTotal;        
     }
}
