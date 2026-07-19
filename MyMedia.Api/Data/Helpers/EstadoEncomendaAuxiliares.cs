namespace MyMedia.Api.Data.Helpers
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
