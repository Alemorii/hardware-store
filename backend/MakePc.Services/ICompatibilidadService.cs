using MakePc.Entities;
using MakePc.Entities.DTOs;

namespace MakePc.Services;

/// <summary>
/// Contrato del motor de reglas de compatibilidad entre componentes de PC.
/// </summary>
public interface ICompatibilidadService
{
    ValidacionArmadoDto Validar(Armado armado);
    bool EsCompatibleConArmado(Armado armado, Producto candidato);
}
