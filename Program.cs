using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography;

/*
 * ====================================================================================
 * Exemplo Didático de Polimorfismo em C#
 * Autor: Ives Lima Batista
 * Objetivo: Demonstrar os conceitos de Polimorfismo Estático e Dinâmico.
 * ====================================================================================
 */

namespace Polimorfismo
{
    #region POLIMORFISMO ESTÁTICO (SOBRECARGA DE MÉTODOS)
    
    /*
     * PARTE 1: POLIMORFISMO ESTÁTICO (SOBRECARGA DE MÉTODOS)
     * O polimorfismo estático é resolvido em tempo de compilação. Ele permite que
     * tenhamos múltiplos métodos com o mesmo nome, desde que as suas assinaturas
     * (ou seja, o número e/ou tipo dos parâmetros) sejam diferentes.
     */

    /// <summary>
    /// Uma classe para demonstrar a sobrecarga de métodos (polimorfismo estático).
    /// </summary>
    public class Calculadora
    {
        /// <summary>
        /// Método Somar que aceita dois inteiros.
        /// </summary>
        public int Somar(int a, int b)
        {
            Console.WriteLine($"Parâmetros fornecidos: {a} e {b}. Usando a versão Somar(int, int)");
            return a + b;
        }

        /// <summary>
        /// Uma SOBRECARGA do método Somar. Mesmo nome, mas assinatura diferente.
        /// Agora, aceita três inteiros.
        /// </summary>
        public int Somar(int a, int b, int c)
        {
            Console.WriteLine($"Parâmetros fornecidos: {a}, {b} e {c}. Usando a versão Somar(int, int, int)");
            return a + b + c;
        }

        /// <summary>
        /// Outra SOBRECARGA. Mesmo nome, mas agora com parâmetros do tipo double.
        /// O compilador saberá qual método chamar com base nos tipos de dados passados.
        /// </summary>
        public double Somar(double a, double b)
        {
            Console.WriteLine($"Parâmetros fornecidos: {a} e {b}. Usando a versão Somar(double, double)");
            return a + b;
        }
    }

    #endregion

    #region POLIMORFISMO DINÂMICO (SOBRESCRITA DE MÉTODOS)

    /*
     * PARTE 2: POLIMORFISMO DINÂMICO (SOBRESCRITA DE MÉTODOS)
     * O polimorfismo dinâmico ocorre em tempo de execução. Usamos classes `base` e derivadas
     * com métodos `virtual` e `override` para implementá-lo.
     */

    /// <summary>
    /// Classe base que representa um Animal genérico.
    /// Contém um método `virtual` que pode ser sobrescrito pelas classes filhas.
    /// </summary>
    public class Animal
    {
        public string Nome { get; set; }

        public Animal(string nome)
        {
            Nome = nome;
        }

        /// <summary>
        /// Método VIRTUAL. Isso significa que qualquer classe que herdar de Animal
        /// PODE (mas não é obrigada a) fornecer uma implementação diferente para este método.
        /// A decisão de qual método `FazerSom` chamar será tomada em tempo de execução.
        /// </summary>
        public virtual void FazerSom()
        {
            Console.WriteLine($"{Nome} faz um som genérico.");
        }
    }

    /// <summary>
    /// Classe derivada que herda de Animal.
    /// Ela SOBRESCREVE (override) o comportamento do método `FazerSom`.
    /// </summary>
    public class Cachorro : Animal
    {
        // O construtor do Cachorro chama o construtor da classe base (Animal)
        public Cachorro(string nome) : base(nome) { }

        /// <summary>
        /// Usamos a palavra-chave `override` para fornecer uma implementação específica
        /// do método `FazerSom` para a classe Cachorro.
        /// </summary>
        public override void FazerSom()
        {
            Console.WriteLine($"{Nome} faz: Au au!");
        }
    }

    /// <summary>
    /// Outra classe derivada que também sobrescreve `FazerSom`.
    /// </summary>
    public class Gato : Animal
    {
        public Gato(string nome) : base(nome) { }

        /// <summary>
        /// A implementação de `FazerSom` para o Gato é diferente da do Cachorro.
        /// </summary>
        public override void FazerSom()
        {
            Console.WriteLine($"{Nome} faz: Miau!");
        }
    }

    #endregion
    
    class Program
    {
        static void Main(string[] args)
        {
            bool sair = false; // Cria uma flag para determinar se o usuário optou ou não por sair da aplicação.

            // "Loop" principal do menu. Continuará a executar até que a opção de sair seja escolhida.
            while (!sair)
            {
                Console.Clear(); // Limpa a tela
                
                // Exibe um menu interativo na tela
                Console.WriteLine("==================== MENU PRINCIPAL ====================");
                Console.WriteLine("1. Polimorfismo estático - Sobrecarga de métodos");
                Console.WriteLine("2. Polimorfismo dinâmico - Sobrescrita de métodos");
                Console.WriteLine("0. Sair do programa");
                Console.WriteLine("========================================================");
                Console.Write("Escolha uma opção: ");

                // Tenta converter a entrada do usuário para um número inteiro
                if (int.TryParse(Console.ReadLine(), out int opcao))
                {
                    // Usa uma estrutura 'switch' para decidir qual método invocar
                    switch (opcao)
                    {
                        case 1:
                            Console.Clear(); // Limpa a tela.
                            
                            Calculadora calculadora = new Calculadora(); // Cria um objeto para chamar os métodos da classe Calculadora
                            
                            // Variáveis para receber os resultados dos cálculos realizados.
                            int resultado1, resultado2;
                            double resultado3;
                            
                            // Atribui a cada variável o resultado da execução de cada um dos métodos.
                            resultado1 = calculadora.Somar(2, 3);
                            resultado2 = calculadora.Somar(3, 2, 1);
                            resultado3 = calculadora.Somar(6.5, 3.5);
                            
                            Console.WriteLine("\nPressione qualquer tecla para continuar..."); // Exibe uma mensagem na tela.
                            Console.ReadKey(); // Pausa a execução e aguarda pressionamento de tecla pelo usuário.
                            Console.Clear(); // Limpa a tela.
                            
                            // Exibe os resultados da execução de cada método.
                            Console.WriteLine($"O resultado do primeiro cálculo (dois números inteiros 2 e 3) é {resultado1}.");
                            Console.WriteLine($"O resultado do segundo cálculo (três números inteiros 3, 2 e 1) é {resultado2}.");
                            Console.WriteLine($"O resultado do terceiro cálculo (dois números decimais 6.5 e 3.5) é {resultado3}.");
                            Console.WriteLine("\nOs três métodos possuem o mesmo nome, Somar(). A quantidade de parâmetros entre eles é diferente.");
                            Console.WriteLine("\nPerceba que ao passar a quantidade de parâmetros esperada, o compilador decide qual método executar.");
                            
                            break; // Sai da estrutura 'switch'.

                        case 2:
                            Console.Clear(); // Limpa a tela.
                            
                            Console.WriteLine("Criando uma lista de objetos da classe Animal."); // Exibe uma mensagem na tela...
                            List<Animal> animais = new List<Animal>(); // ...e cria uma lista de objetos da classe 'Animal'.
                            
                            Console.WriteLine("\nCriando objetos da classe base (Animal) e derivadas (Cachorro e Gato)."); // Exibe uma mensagem na tela...
                            
                            // ...e cria objetos das classes 'Animal' e derivadas.
                            Animal animalGenerico = new Animal("Animal genérico");
                            Cachorro cachorro = new Cachorro("Rex");
                            Gato gato = new Gato("Frajola");
                            
                            // Exibe mensagens informativas na tela...
                            Console.WriteLine("\nAdicionando os objetos à lista que criamos. Temos um objeto da classe Animal e um objeto de cada derivada, Cachorro e Gato.");
                            Console.WriteLine("\nPerceba que, por serem derivadas da classe Animal, os objetos do tipo Cachorro e Gato podem ser adicionados à lista criada.");
                            
                            // ...e adiciona os objetos recém-criados à lista criada acima.
                            animais.Add(animalGenerico);
                            animais.Add(cachorro);
                            animais.Add(gato);

                            Console.WriteLine("\nPressione qualquer tecla para continuar..."); // Exibe uma mensagem na tela
                            Console.ReadKey(); // Pausa a execução e aguarda pressionamento de tecla pelo usuário
                            Console.Clear(); // Limpa a tela
                            
                            Console.WriteLine("Percorrendo a lista de animais que adicionamos:\n"); // Exibe uma mensagem informativa na tela...
                            
                            // Percorre a lista de objetos criada e recém-alimentada...
                            foreach (var animal in animais)
                            {
                                animal.FazerSom(); // ...executando o método 'FazerSom()' para cada objeto da lista.
                            }
                            
                            break; // Sai da estrutura 'switch'.

                        case 0:
                            sair = true; // Altera a flag para sair do loop while.
                            Console.WriteLine("Saindo... Obrigado por utilizar o programa!"); // Exibe uma mensagem final na tela.
                            break; // Sai da estrutura 'switch'.

                        default:
                            Console.WriteLine("Opção inválida! Por favor, tente novamente."); // Exibe uma mensagem informativa na tela.
                            break; // Sai da estrutura 'switch'.
                    }
                }
                else
                {
                    Console.WriteLine("Entrada inválida! Por favor, digite um número correspondente à opção."); // Exibe uma mensagem informativa na tela.
                }

                // Pausa a execução para que o usuário possa ver o resultado antes do menu ser exibido novamente.
                if (!sair)
                {
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu..."); // Exibe uma mensagem na tela.
                    Console.ReadKey(); // Pausa a execução e aguarda pressionamento de tecla pelo usuário.
                }
            }
        }
    }
}