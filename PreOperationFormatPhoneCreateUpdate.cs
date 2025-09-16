using System;
using Microsoft.Xrm.Sdk;
using System.Text.RegularExpressions;

namespace D365PackageProject
{
	// Classe de plugin para formatar o telefone antes da operação de criação/atualização
	public class PreOperationFormatPhoneCreateUpdate : IPlugin
	{
		// Método principal executado pelo Dynamics 365
		public void Execute(IServiceProvider serviceProvider)
		{
			// Obtém o contexto de execução do serviço
			// Casting é necessário pois GetService retorna um objeto genérico
			IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

			// Verifica se o parâmetro de entrada "Target" existe
			if (!context.InputParameters.ContainsKey("Target"))
				throw new InvalidPluginExecutionException("Target não encontrado");

			// Obtém a entidade de destino do parâmetro de entrada
			// Casting é necessário para acessar os atributos da entidade
			var entity = context.InputParameters["Target"] as Entity;

			// Verifica se a entidade possui o atributo "telephone1"
			if(!entity.Attributes.Contains("telephone1"))
				return;


			// Obtém o valor do telefone comercial
			// Casting para string pois o valor pode ser de qualquer tipo
			string phoneNumber = (string)entity["telephone1"];

			// Remove todos os caracteres não numéricos do telefone
			// Regex: "[\^\d]" significa qualquer caractere que não seja dígito
			// Substitui por vazio, deixando apenas os números
			var formattedNumber = Regex.Replace(phoneNumber, @"[^\d]", "");

			// Atualiza o atributo "telephone1" com o número formatado
			entity["telephone1"] = formattedNumber;
		}
	}
}
