using MakePc.Entities;
using MakePc.Entities.DTOs;

namespace MakePc.Services;

/// <summary>
/// Evalúa compatibilidad física, eléctrica y de interfaz entre los componentes de un armado.
/// </summary>
public class CompatibilidadService : ICompatibilidadService
{
    private const int PotenciaBaseSistemaWatts = 100;
    private const double MargenRecomendadoFuente = 1.20;

    public ValidacionArmadoDto Validar(Armado armado)
    {
        return ValidarItems(armado.Items);
    }

    public bool EsCompatibleConArmado(Armado armado, Producto candidato)
    {
        var maxCantidad = candidato.Categoria?.MaxCantidad ?? 1;
        var baseItems = armado.Items
            .Where(i => maxCantidad == 1
                ? i.Producto?.CategoriaId != candidato.CategoriaId
                : i.ProductoId != candidato.Id)
            .ToList();

        var erroresBase = ContarErrores(ValidarItems(baseItems));

        var simulados = new List<ArmadoProducto>(baseItems)
        {
            new ArmadoProducto
            {
                ArmadoId = armado.Id,
                ProductoId = candidato.Id,
                Producto = candidato,
                Cantidad = 1
            }
        };

        var erroresConCandidato = ContarErrores(ValidarItems(simulados));
        return erroresConCandidato <= erroresBase;
    }

    private static int ContarErrores(ValidacionArmadoDto validacion) =>
        validacion.Issues.Count(i => i.Tipo == "error");

    private static ValidacionArmadoDto ValidarItems(IEnumerable<ArmadoProducto> items)
    {
        var issues = new List<CompatibilidadIssueDto>();
        var lista = items.Where(i => i.Producto is not null).ToList();

        var cpu = lista.Select(i => i.Producto).OfType<Procesador>().FirstOrDefault();
        var mobo = lista.Select(i => i.Producto).OfType<Motherboard>().FirstOrDefault();
        var gpu = lista.Select(i => i.Producto).OfType<PlacaDeVideo>().FirstOrDefault();
        var fuente = lista.Select(i => i.Producto).OfType<Fuente>().FirstOrDefault();
        var gabinete = lista.Select(i => i.Producto).OfType<Gabinete>().FirstOrDefault();

        var rams = lista
            .Where(i => i.Producto is MemoriaRam)
            .Select(i => (Ram: (MemoriaRam)i.Producto!, i.Cantidad))
            .ToList();

        var storages = lista
            .Where(i => i.Producto is Almacenamiento)
            .Select(i => (Storage: (Almacenamiento)i.Producto!, i.Cantidad))
            .ToList();

        ValidarCpuMotherboard(cpu, mobo, issues);
        ValidarMotherboardRam(mobo, rams, issues);
        ValidarMotherboardGabinete(mobo, gabinete, issues);
        ValidarGpuGabinete(gpu, gabinete, issues);
        ValidarAlmacenamientoMotherboard(mobo, storages, issues);

        var potenciaEstimada = CalcularPotenciaEstimada(cpu, gpu);
        ValidarFuente(fuente, potenciaEstimada, issues);
        ValidarGraficosIntegrados(cpu, gpu, issues);

        return new ValidacionArmadoDto
        {
            EsCompatible = !issues.Any(i => i.Tipo == "error"),
            PotenciaEstimadaWatts = potenciaEstimada,
            Issues = issues
        };
    }

    private static void ValidarCpuMotherboard(Procesador? cpu, Motherboard? mobo, List<CompatibilidadIssueDto> issues)
    {
        if (cpu is null || mobo is null)
        {
            return;
        }

        if (cpu.Socket != mobo.Socket)
        {
            issues.Add(new CompatibilidadIssueDto
            {
                Tipo = "error",
                CategoriaAfectada = "Motherboards",
                Mensaje = $"El procesador ({cpu.Socket}) no es compatible con el socket de la motherboard ({mobo.Socket})."
            });
        }
    }

    private static void ValidarMotherboardRam(
        Motherboard? mobo,
        List<(MemoriaRam Ram, int Cantidad)> rams,
        List<CompatibilidadIssueDto> issues)
    {
        if (mobo is null || rams.Count == 0)
        {
            return;
        }

        foreach (var (ram, _) in rams)
        {
            if (ram.Tipo != mobo.TipoMemoria)
            {
                issues.Add(new CompatibilidadIssueDto
                {
                    Tipo = "error",
                    CategoriaAfectada = "Memorias RAM",
                    Mensaje = $"La memoria {ram.Nombre} ({ram.Tipo}) no es compatible con la motherboard ({mobo.TipoMemoria})."
                });
            }
        }

        var totalModulos = rams.Sum(r => r.Ram.Modulos * r.Cantidad);
        if (totalModulos > mobo.SlotsRam)
        {
            issues.Add(new CompatibilidadIssueDto
            {
                Tipo = "error",
                CategoriaAfectada = "Memorias RAM",
                Mensaje = $"Se requieren {totalModulos} slots de RAM pero la motherboard solo dispone de {mobo.SlotsRam}."
            });
        }

        var totalGb = rams.Sum(r => r.Ram.CapacidadGb * r.Cantidad);
        if (totalGb > mobo.MaxRamGb)
        {
            issues.Add(new CompatibilidadIssueDto
            {
                Tipo = "error",
                CategoriaAfectada = "Memorias RAM",
                Mensaje = $"La capacidad total de RAM ({totalGb} GB) supera el máximo soportado por la motherboard ({mobo.MaxRamGb} GB)."
            });
        }
    }

    private static void ValidarMotherboardGabinete(Motherboard? mobo, Gabinete? gabinete, List<CompatibilidadIssueDto> issues)
    {
        if (mobo is null || gabinete is null)
        {
            return;
        }

        // Comparación numérica en C# (ITX=1 < MicroATX=2 < ATX=3 < EATX=4), nunca en SQL string.
        if (mobo.FactorForma > gabinete.FactorFormaMaximo)
        {
            issues.Add(new CompatibilidadIssueDto
            {
                Tipo = "error",
                CategoriaAfectada = "Gabinetes",
                Mensaje = $"La motherboard ({mobo.FactorForma}) no entra en el gabinete (soporta hasta {gabinete.FactorFormaMaximo})."
            });
        }
    }

    private static void ValidarGpuGabinete(PlacaDeVideo? gpu, Gabinete? gabinete, List<CompatibilidadIssueDto> issues)
    {
        if (gpu is null || gabinete is null)
        {
            return;
        }

        if (gpu.LongitudMm > gabinete.MaxLongitudGpuMm)
        {
            issues.Add(new CompatibilidadIssueDto
            {
                Tipo = "error",
                CategoriaAfectada = "Gabinetes",
                Mensaje = $"La placa de video mide {gpu.LongitudMm} mm y supera el largo máximo del gabinete ({gabinete.MaxLongitudGpuMm} mm)."
            });
        }
    }

    private static void ValidarAlmacenamientoMotherboard(
        Motherboard? mobo,
        List<(Almacenamiento Storage, int Cantidad)> storages,
        List<CompatibilidadIssueDto> issues)
    {
        if (mobo is null || storages.Count == 0)
        {
            return;
        }

        var nvmeCount = storages
            .Where(s => s.Storage.Tipo == TipoAlmacenamiento.NVMe)
            .Sum(s => s.Cantidad);

        if (nvmeCount > mobo.SlotsM2)
        {
            issues.Add(new CompatibilidadIssueDto
            {
                Tipo = "error",
                CategoriaAfectada = "Almacenamiento",
                Mensaje = $"Se seleccionaron {nvmeCount} unidades NVMe pero la motherboard solo tiene {mobo.SlotsM2} slots M.2."
            });
        }
    }

    private static int CalcularPotenciaEstimada(Procesador? cpu, PlacaDeVideo? gpu)
    {
        if (cpu is null && gpu is null)
        {
            return 0;
        }

        return (cpu?.TdpWatts ?? 0) + (gpu?.TdpWatts ?? 0) + PotenciaBaseSistemaWatts;
    }

    private static void ValidarFuente(Fuente? fuente, int potenciaEstimada, List<CompatibilidadIssueDto> issues)
    {
        if (fuente is null || potenciaEstimada == 0)
        {
            return;
        }

        if (fuente.PotenciaWatts < potenciaEstimada)
        {
            issues.Add(new CompatibilidadIssueDto
            {
                Tipo = "error",
                CategoriaAfectada = "Fuentes",
                Mensaje = $"La fuente de {fuente.PotenciaWatts}W es insuficiente para el consumo estimado ({potenciaEstimada}W)."
            });
            return;
        }

        var recomendada = (int)Math.Ceiling(potenciaEstimada * MargenRecomendadoFuente);
        if (fuente.PotenciaWatts < recomendada)
        {
            issues.Add(new CompatibilidadIssueDto
            {
                Tipo = "warning",
                CategoriaAfectada = "Fuentes",
                Mensaje = $"La fuente de {fuente.PotenciaWatts}W tiene poco margen sobre el consumo estimado ({potenciaEstimada}W). Se recomienda al menos {recomendada}W."
            });
        }
    }

    private static void ValidarGraficosIntegrados(Procesador? cpu, PlacaDeVideo? gpu, List<CompatibilidadIssueDto> issues)
    {
        if (cpu is not null && !cpu.GraficosIntegrados && gpu is null)
        {
            issues.Add(new CompatibilidadIssueDto
            {
                Tipo = "warning",
                CategoriaAfectada = "Placas de Video",
                Mensaje = $"El procesador {cpu.Nombre} no tiene gráficos integrados; necesitás agregar una placa de video para dar imagen."
            });
        }
    }
}
