using InnLex.Api.Dtos;
using InnLex.Api.Notification;
using InnLex.Domain.Identity;
using InnLex.Domain.Models.Agenda;
using InnLex.Domain.Models.Agenda.Tarefas;
using InnLex.Domain.Models.Atendimentos;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Pessoas;
using InnLex.Shared.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace InnLex.Api.Controllers
{
    public class EnumController : MainController
    {
        public EnumController(INotificator notificador, IAspNetUser user) : base(notificador, user)
        {
        }

        [HttpGet("recursos/{addEmpty:bool}")]
        public IActionResult Recursos(bool addEmpty = false) => CustomResponse(GetList<Recurso>(addEmpty));

        [HttpGet("tipo-acesso/{addEmpty:bool}")]
        public IActionResult TipoAcesso(bool addEmpty = false) => CustomResponse(GetList<TipoAcesso>(addEmpty));

        [HttpGet("tipo-instancia/{addEmpty:bool}")]
        public IActionResult TipoInstancia(bool addEmpty = false) => CustomResponse(GetList<TipoInstancia>(addEmpty));

        [HttpGet("tipo-polo/{addEmpty:bool}")]
        public IActionResult TipoPolo(bool addEmpty = false) => CustomResponse(GetList<TipoPolo>(addEmpty));

        [HttpGet("tipo-conta-bancaria/{addEmpty:bool}")]
        public IActionResult TipoContaBancaria(bool addEmpty = false) => CustomResponse(GetList<TipoContaBancaria>(addEmpty));

        [HttpGet("tipo-email/{addEmpty:bool}")]
        public IActionResult TipoEmail(bool addEmpty = false) => CustomResponse(GetList<TipoEmail>(addEmpty));

        [HttpGet("tipo-endereco/{addEmpty:bool}")]
        public IActionResult TipoEndereco(bool addEmpty = false) => CustomResponse(GetList<TipoEndereco>(addEmpty));

        [HttpGet("tipo-perfil/{addEmpty:bool}/{usuario:bool}")]
        public IActionResult TipoPerfilEnum(bool addEmpty = false, bool usuario = false)
        {
            var items = GetList<TipoPerfil>(addEmpty);

            if (!usuario)
                items.RemoveAt(items.FindIndex(x => (TipoPerfil)x.Value == TipoPerfil.Usuario));

            return CustomResponse(items);
        }

        [HttpGet("tipo-pessoa/{addEmpty:bool}")]
        public IActionResult TipoPessoa(bool addEmpty = false) => CustomResponse(GetList<TipoPessoa>(addEmpty));

        [HttpGet("tipo-telefone/{addEmpty:bool}")]
        public IActionResult TipoTelefone(bool addEmpty = false) => CustomResponse(GetList<TipoTelefone>(addEmpty));

        [HttpGet("tratamento/{addEmpty:bool}")]
        public IActionResult Tratamento(bool addEmpty = false) => CustomResponse(GetList<Tratamento>(addEmpty));

        [HttpGet("prioridade/{addEmpty:bool}")]
        public IActionResult Prioridade(bool addEmpty = false) => CustomResponse(GetList<Prioridade>(addEmpty));

        [HttpGet("uf/{addEmpty:bool}")]
        public IActionResult Uf(bool addEmpty = false)
        {
            var list = new List<EnumDto>();

            if (addEmpty)
                list.Add(new EnumDto { Value = null, Label = "" });

            list.Add(new EnumDto { Label = "Acre", Value = "AC" });
            list.Add(new EnumDto { Label = "Alagoas", Value = "AL" });
            list.Add(new EnumDto { Label = "Amapá", Value = "AP" });
            list.Add(new EnumDto { Label = "Amazonas", Value = "AM" });
            list.Add(new EnumDto { Label = "Bahia", Value = "BA" });
            list.Add(new EnumDto { Label = "Ceará", Value = "CE" });
            list.Add(new EnumDto { Label = "Espírito Santo", Value = "ES" });
            list.Add(new EnumDto { Label = "Goiás", Value = "GO" });
            list.Add(new EnumDto { Label = "Maranhão", Value = "MA" });
            list.Add(new EnumDto { Label = "Mato Grosso", Value = "MT" });
            list.Add(new EnumDto { Label = "Mato Grosso do Sul", Value = "MS" });
            list.Add(new EnumDto { Label = "Minas Gerais", Value = "MG" });
            list.Add(new EnumDto { Label = "Pará", Value = "PA" });
            list.Add(new EnumDto { Label = "Paraíba", Value = "PB" });
            list.Add(new EnumDto { Label = "Paraná", Value = "PR" });
            list.Add(new EnumDto { Label = "Pernambuco", Value = "PE" });
            list.Add(new EnumDto { Label = "Piauí", Value = "PI" });
            list.Add(new EnumDto { Label = "Rio de Janeiro", Value = "RJ" });
            list.Add(new EnumDto { Label = "Rio Grande do Norte", Value = "RN" });
            list.Add(new EnumDto { Label = "Rio Grande do Sul", Value = "RS" });
            list.Add(new EnumDto { Label = "Rondônia", Value = "RO" });
            list.Add(new EnumDto { Label = "Roraima", Value = "RR" });
            list.Add(new EnumDto { Label = "Santa Catarina", Value = "SC" });
            list.Add(new EnumDto { Label = "São Paulo", Value = "SP" });
            list.Add(new EnumDto { Label = "Sergipe", Value = "SE" });
            list.Add(new EnumDto { Label = "Tocantins", Value = "TO" });
            list.Add(new EnumDto { Label = "Distrito Federal", Value = "DF" });

            return CustomResponse(list);
        }

        [HttpGet("prazo/tipo-alerta/{addEmpty:bool}")]
        public IActionResult PrazoTipoAlerta(bool addEmpty = false) => CustomResponse(GetList<TipoAlerta>(addEmpty));

        [HttpGet("tarefa/tipo-prioridade/{addEmpty:bool}")]
        public IActionResult TarefaTipoPrioridade(bool addEmpty = false) => CustomResponse(GetList<TipoPrioridade>(addEmpty));

        [HttpGet("tarefa/tipo-tarefa/{addEmpty:bool}")]
        public IActionResult TarefaTipoTarefa(bool addEmpty = false) => CustomResponse(GetList<TipoVinculo>(addEmpty));

        [HttpGet("tipo-alerta/{addEmpty:bool}")]
        public IActionResult TipoAlerta(bool addEmpty = false) => CustomResponse(GetList<TipoAlerta>(addEmpty));

        [HttpGet("tipo-recorrencia/{addEmpty:bool}")]
        public IActionResult TipoRecorrencia(bool addEmpty = false) => CustomResponse(GetList<TipoRecorrencia>(addEmpty));

        [HttpGet("tipo-modalidade/{addEmpty:bool}")]
        public IActionResult EventoTipoModalidade(bool addEmpty = false) => CustomResponse(GetList<TipoModalidade>(addEmpty));

        private static List<EnumDto> GetList<T>(bool addEmpty = false) where T : Enum
        {
            var list = new List<EnumDto>();

            if (addEmpty)
                list.Add(new EnumDto { Value = null, Label = "" });

            list.AddRange(EnumExtensions.GetList<T>().Select(x => new EnumDto { Value = x.Key, Label = x.Value }));

            return list;
        }
    }
}
