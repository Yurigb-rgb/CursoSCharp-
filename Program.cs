using CursoCSharp.ClassesEMetodos;
using CursoCSharp.Colocoes;
using CursoCSharp.EstruturaDeControle;
using CursoCSharp.Fundamentos;
using System;
using System.Collections.Generic;


namespace CursoCSharp;

class Program
{
    static void Main(string[] args)
    {
        var central = new CentralDeExercicios(new Dictionary<string, Action>()
        {
            //fundamentos
            {"Primeiro Programa - Fundamentos", PrimeiroPrograma.Executar},
            {"Comentarios - Fundamentos", Comentarios.Executar},
            {"Variaveis e Constantes - Fundamentos", VariaveisEConstantes.Executar},
            {"Inferência - Fundamentos", Inferência.Executar},
            {"Interpolação - Fundamentos", Interpolação.Executar},
            {"Notação Ponto - Fundamentos", NotacaoPonto.Executar},
            {"Lendo Dados - Fundamentos", LendoDados.Executar},
            {"Formatando Numero - Fundamentos", FormatandoNumero.Executar},
            {"Conversões - Fundamentos",Conversoes.Executar},
            {"Operadores aritmeticos - Fundamentos",OperadoresAritmeticos.Executar},
            {"Operadores Relacionais - Fundamentos",OperadoresRelacionais.Executar},
            {"Operadores Logícos - Fundamentos",OperadoresLogicos.Executar},
            {"Operadores de Atribuição  - Fundamentos",OperadoresAtribuicao.Executar},
            {"Operadores Unarios  - Fundamentos",OperadoresUnarios.Executar},
            { "Operador Ternário  - Fundamentos", OperadorTernario.Executar },
          

            //Estrutura de Controle
            {"Estrutura If - Estrutura de Controle", EstruturaIf.Executar },
            {"Estrutura If/Else - Estrutura de Controle",EstruturaIfElse.Executar },
            {"Estrutura If/Else/If - Estrutura de Controle",EstruturaIfElseif.Executar },
            {"Estrutura Switch - Estrutura de Controle",EstruturaSwitch.Executar },
            {"Estrutura While  - Estrutura de Controle",EstruturaWhile.Executar },
            {"Estrutura Do While  - Estrutura de Controle",EstruturaDoWhile.Executar },
            {"Estrutura For - Estrutura de Controle",EstruturaFor.Executar },
            {"Estrutura Foreach - Estrutura de Controle",EstruturaForEach.Executar },
           {"Usando Continue - Estrutura de Controle",UsandoContinue.Executar },

            //Classes e Metodos
            {"Membros - Classes e Metodos",Membros.Executar },
            {"Construtores - Classes e Metodos",Construtores.Executar },
            {"Metodos Com Retorno - Classes e Metodos",MetodosComRetorno.Executar},
            {"Metodos Estaticos - Classes e Metodos",CalculadoraEstatica.Executar},
            {"Atributos Estaticos - Classes e Metodos",AtributosEstaticos.Executar},
            {"Desafio Atributos - Classes e Metodos",DesafioAtributos.Executar},
            {"Params - Classes e Metodos",Params.Executar},
            {"Parametros Nomeados - Classes e Metodos",ParametrosNomeados.Executar},
            {"Get Set - Classes e Metodos",GetSet.Executar},
            {"Props - Classes e Metodos",Props.Executar},
            {"Readonly - Classes e Metodos",Readonly.Executar},
            {"Enum - Classes e Metodos",ExemploEnum.Executar},
            {"Struct - Classes e Metodos",ExemploStruct.Executar},
            {"Stuct Vs Classe - Classes e Metodos",StructVsClasse.Executar},
            {"Valor Vs Referência - Classes e Metodos",ValorVsReferencia.Executar},
            {"Parâmetros Por Referência - Classes e Metodos",ParametrosPorReferencia.Executar},
            {"Parametro por Padrao - Classes e Metodos",ParametroPadrao.Executar},

            //Colecöes 
            { "Array  - Colecoes",Colocoes.Array.Executar},
            { "List  - Colecoes",ColecoesList.Executar},
            { "ArrayList  - Colecoes",ColecoesArrayList.Executar},
            { "Set  - Colecoes",ColecoesSet.Executar},
            { "Queue - Colecoes",ColecoesQueue.Executar},
            { "Igualdade - Colecoes",Igualdade.Executar},
            { "Stack - Colecoes",ColecoesStack.Executar},
            { "Dictionary - Colecoes",ColecoesDictionary.Executar},



        }); 

        central.SelecionarEExecutar();
    }
}

