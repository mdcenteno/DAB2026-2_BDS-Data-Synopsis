using System;
using System.Collections.Generic;

namespace DAB2026_2_BDS_Data_Synopsis
{
    /// <summary>
    /// Implementa um Count Min Sketch para estimar a frequência aproximada de itens em um fluxo.
    /// O contador pode superestimar frequências devido a colisões, mas nunca deve subestimá-las.
    /// </summary>
    public class CountMinSketch
    {
        private readonly int[,] table;
        private readonly uint[] seeds;
        private readonly HashSet<int> observedItems;

        /// <summary>
        /// Inicializa a tabela do Count Min Sketch com a quantidade de linhas e colunas informada.
        /// </summary>
        /// <param name="depth">Quantidade de funções de hash independentes usadas para cada item.</param>
        /// <param name="width">Quantidade de contadores existentes em cada linha da tabela.</param>
        public CountMinSketch(int depth, int width)
        {
            if (depth <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(depth), "A quantidade de linhas deve ser maior que zero.");
            }

            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width), "A largura deve ser maior que zero.");
            }

            table = new int[depth, width];
            seeds = new uint[depth];
            observedItems = new HashSet<int>();

            for (int row = 0; row < depth; row++)
            {
                seeds[row] = unchecked(0x9e3779b9u * (uint)(row + 1));
            }
        }

        /// <summary>
        /// Obtém a quantidade de linhas da tabela do sketch.
        /// </summary>
        public int Depth => table.GetLength(0);

        /// <summary>
        /// Obtém a quantidade de colunas da tabela do sketch.
        /// </summary>
        public int Width => table.GetLength(1);

        /// <summary>
        /// Recebe um item do fluxo e incrementa um contador em cada linha da tabela.
        /// </summary>
        /// <param name="item">Item cuja ocorrência deve ser registrada.</param>
        /// <returns>A estimativa atual da frequência do item após o registro.</returns>
        public int Receive(int item)
        {
            observedItems.Add(item);

            for (int row = 0; row < Depth; row++)
            {
                int column = Hash(item, row);
                table[row, column]++;
            }

            return Estimate(item);
        }

        /// <summary>
        /// Estima a frequência de um item consultando todos os contadores associados a ele.
        /// </summary>
        /// <param name="item">Item cuja frequência aproximada será consultada.</param>
        /// <returns>O menor valor encontrado nas linhas da tabela, que corresponde à estimativa do sketch.</returns>
        /// <remarks>
        /// O valor pode ser maior que a frequência real quando outros itens compartilham contadores por colisão.
        /// </remarks>
        public int Estimate(int item)
        {
            int estimate = int.MaxValue;

            for (int row = 0; row < Depth; row++)
            {
                int column = Hash(item, row);
                estimate = Math.Min(estimate, table[row, column]);
            }

            return estimate;
        }

        /// <summary>
        /// Obtém as estimativas de frequência de todos os itens recebidos até o momento.
        /// </summary>
        /// <returns>
        /// Um dicionário ordenado em que cada chave é um item observado e cada valor é sua frequência estimada.
        /// </returns>
        public SortedDictionary<int, int> PublishResults()
        {
            SortedDictionary<int, int> output = new SortedDictionary<int, int>();

            foreach (int item in observedItems)
            {
                output[item] = Estimate(item);
            }

            return output;
        }

        /// <summary>
        /// Calcula a coluna da tabela correspondente ao item em uma linha específica.
        /// </summary>
        /// <param name="item">Item que será convertido em um índice.</param>
        /// <param name="row">Índice da linha, usado para selecionar uma variação da função de hash.</param>
        /// <returns>Uma posição entre zero e <see cref="Width"/> - 1.</returns>
        private int Hash(int item, int row)
        {
            uint hash = unchecked((uint)item);
            hash ^= seeds[row];
            hash ^= hash >> 16;
            hash *= 0x7feb352du;
            hash ^= hash >> 15;
            hash *= 0x846ca68bu;
            hash ^= hash >> 16;

            return (int)(hash % (uint)Width);
        }
    }
}
