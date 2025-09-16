using Microsoft.Xrm.Sdk;
using System;

namespace D365PackageProject
{
	public class PostOperationFormatPhoneOnRetrieveMultiple : IPlugin
	{
		public void Execute(IServiceProvider serviceProvider)
		{
			//Obtendo a execução do provedor do serviço
			IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

			//Verificando se o nome da mensagem é Retrieve ou RetrieveMultiple
			if (context.MessageName.Equals("Retrieve"))
			{
				//Verificando se os parâmetros de saída contêm uma entidade comercial e se é um tipo de entidade
				if (!context.OutputParameters.Contains("BusinessEntity") && context.OutputParameters["BusinessEntity"] is Entity)
					throw new InvalidPluginExecutionException("Entidade de negócio não encontrada");

				//Obtendo a entidade e verificando se ela contém o campo telephone1.
				var entity =(Entity)context.OutputParameters["BusinessEntity"];

				if (!entity.Attributes.Contains("telephone1"))
					return;

				//Tentando analisar telephone1 como long e retornará se a análise não tiver êxito.
				if (!long.TryParse(entity["telephone1"].ToString(), out long phoneNumber))
					return;
				
				//Formatando o número do telefone adicionando parênteses e traços
				var formattedNumber = String.Format("{0:(###) ###-####}", phoneNumber);
				entity["telephone1"]  =formattedNumber;

			}
			else if (context.MessageName.Equals("RetrieveMultiple"))
			{
				//Verificando se os parâmetros de saída contêm BusinessEntityCollection e se é do tipo EntityCollection.
				if (!context.OutputParameters.Contains("BusinessEntityCollection") && context.OutputParameters["BusinessEntityCollection"] is EntityCollection)
					throw new InvalidPluginExecutionException("Entidade de negócio do tipo Entity Collection não foi encontrada");

				//Obtendo a coleção de entidades dos parâmetros de saída
				var entityCollection = (EntityCollection)context.OutputParameters["BusinessEntityCollection"];

				//Itere por meio de cada entidade da coleção de entidades
				foreach (var entity in entityCollection.Entities)
				{
					if(entity.Attributes.Contains("telephone1") && entity["telephone1"] != null)
					{
						if (long.TryParse(entity["telephone1"].ToString(), out long phoneNumber))
						{
							var formattedNumber  = String.Format("{0:(###) ###-####}", phoneNumber);
							entity["telephone1"] = formattedNumber;
						}
					}
				}
			}
		}
	}
}
