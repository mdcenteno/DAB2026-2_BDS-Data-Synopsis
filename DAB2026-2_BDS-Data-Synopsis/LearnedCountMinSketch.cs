using System;
using System.Collections.Generic;

namespace DAB2026_2_BDS_Data_Synopsis
{
    /// <summary>
    /// Combina um Count-Min Sketch com contadores Space-Saving limitados que aprendem
    /// os itens mais frequentes e podem reduzir o erro de suas estimativas.
    /// </summary>
    public class LearnedCountMinSketch
    {
        private readonly CountMinSketch countMinSketch;
        private readonly Dictionary<int, int> learnedCounters;
        private readonly HashSet<int> observedItems;
        private readonly int candidateCapacity;

        /// <summary>
        /// Inicializa o sketch aprendido.
        /// </summary>
        /// <param name="depth">Quantidade de linhas do Count-Min Sketch.</param>
        /// <param name="width">Quantidade de contadores em cada linha do Count-Min Sketch.</param>
        /// <param name="candidateCapacity">Quantidade máxima de itens acompanhados pelo modelo aprendido.</param>
        public LearnedCountMinSketch(int depth, int width, int candidateCapacity, int AdjustLcms)
        {
            if (candidateCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(candidateCapacity), "A capacidade do modelo deve ser maior que zero.");
            }

            countMinSketch = new CountMinSketch(depth - AdjustLcms, width);
            learnedCounters = new Dictionary<int, int>(candidateCapacity * AdjustLcms);
            observedItems = new HashSet<int>();
            this.candidateCapacity = candidateCapacity;
        }

        /// <summary>
        /// Obtém a quantidade de linhas do Count-Min Sketch subjacente.
        /// </summary>
        public int Depth => countMinSketch.Depth;

        /// <summary>
        /// Obtém a quantidade de colunas do Count-Min Sketch subjacente.
        /// </summary>
        public int Width => countMinSketch.Width;

        /// <summary>
        /// Obtém a quantidade máxima de itens mantidos pelo modelo aprendido.
        /// </summary>
        public int CandidateCapacity => candidateCapacity;

        /// <summary>
        /// Obtém a quantidade de itens atualmente acompanhados pelo modelo aprendido.
        /// </summary>
        public int LearnedItemCount => learnedCounters.Count;

        /// <summary>
        /// Registra um item no sketch e atualiza o modelo de itens frequentes.
        /// </summary>
        /// <param name="item">Item recebido do fluxo.</param>
        /// <returns>A estimativa atual da frequência do item.</returns>
        public int Receive(int item)
        {
            countMinSketch.Receive(item);
            observedItems.Add(item);
            UpdateLearnedCounters(item);
            return Estimate(item);
        }

        /// <summary>
        /// Estima a frequência do item usando o menor valor fornecido pelo Count-Min Sketch
        /// e pelo modelo aprendido, quando o item está acompanhado por esse modelo.
        /// </summary>
        /// <param name="item">Item cuja frequência será estimada.</param>
        /// <returns>A estimativa de frequência do item.</returns>
        public int Estimate(int item)
        {
            int estimate = countMinSketch.Estimate(item);
            if (learnedCounters.TryGetValue(item, out int learnedEstimate))
            {
                estimate = Math.Min(estimate, learnedEstimate);
            }

            return estimate;
        }

        /// <summary>
        /// Obtém as estimativas para todos os itens observados.
        /// </summary>
        /// <returns>Um dicionário ordenado de itens para suas frequências estimadas.</returns>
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
        /// Atualiza os contadores Space-Saving: incrementa o contador de um item já acompanhado,
        /// adiciona-o com contagem inicial 1 enquanto houver capacidade ou substitui o item
        /// menos frequente, atribuindo ao novo item a contagem mínima acrescida de 1.
        /// </summary>
        /// <param name="item">Item recebido cuja frequência deve ser incorporada ao modelo aprendido.</param>
        private void UpdateLearnedCounters(int item)
        {
            if (learnedCounters.TryGetValue(item, out int count))
            {
                learnedCounters[item] = count + 1;
                return;
            }

            if (learnedCounters.Count < candidateCapacity)
            {
                learnedCounters[item] = 1;
                return;
            }

            int minimumItem = 0;
            int minimumCount = int.MaxValue;
            foreach (KeyValuePair<int, int> candidate in learnedCounters)
            {
                if (candidate.Value < minimumCount)
                {
                    minimumItem = candidate.Key;
                    minimumCount = candidate.Value;
                }
            }

            learnedCounters.Remove(minimumItem);
            learnedCounters[item] = minimumCount + 1;
        }
    }
}
