namespace MyMedia.Admin.Data.Domain.Helpers
{
    public static class EstadoEncomendaAuxiliares
    {
        public static string EstadoEntrega(this EstadoEncomenda estado) => estado switch
        {
            EstadoEncomenda.Pendente => "Pendente",
            EstadoEncomenda.Enviada => "Enviada",
            EstadoEncomenda.Cancelada => "Cancelada",
            _ => estado.ToString()
        };
    }
}
