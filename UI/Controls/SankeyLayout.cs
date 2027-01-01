using PersFinanceManager.Models.Dashboard;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Arranges a <see cref="BudgetGraph"/>. All bars and flows have the same scale, so their heights can be compared.
    /// </summary>
    /// <param name="Nodes">Position of the nodes.</param>
    /// <param name="Flows">Position of the flows.</param>
    /// <param name="Height">Height of the entire chart.</param>
    public sealed record SankeyLayout(
        IReadOnlyList<SankeyNodeLayout> Nodes, IReadOnlyList<SankeyFlowLayout> Flows, double Height)
    {
        public const double BAR_WIDTH = 12;

        /// <summary>
        /// Height of a label. Bars that are lower still get this much space, so the labels don't overlap.
        /// </summary>
        public const double LABEL_HEIGHT = 36;

        /// <summary>
        /// Keeps very small amounts visible.
        /// </summary>
        private const double MIN_THICKNESS = 2;

        private const double NODE_SPACING = 12;

        /// <summary>
        /// Space between a label and the bars of the next column.
        /// </summary>
        private const double LABEL_SPACING = 8;

        /// <summary>
        /// Share of the minimum height the largest column should at least fill with its bars.
        /// </summary>
        private const double PREFERRED_BAR_SHARE = 0.8;

        /// <summary>
        /// Number of steps used to find the scale. Every step doubles the precision.
        /// </summary>
        private const int SCALE_STEPS = 40;

        /// <summary>
        /// Arranges the graph.
        /// </summary>
        /// <param name="graph">The graph to arrange.</param>
        /// <param name="width">Available width.</param>
        /// <param name="minimumHeight">Height of the chart, unless a column needs more space.</param>
        public static SankeyLayout Create(BudgetGraph graph, double width, double minimumHeight)
        {
            if (graph.Nodes.Count == 0)
                return new SankeyLayout([], [], 0);

            List<List<BudgetNode>> columns = [.. graph.Nodes
                .GroupBy(node => node.Column)
                .OrderBy(column => column.Key)
                .Select(column => column.ToList())];

            // Columns with many small items need more space, as the labels would leave nothing for the bars otherwise.
            double preferredScale = minimumHeight * PREFERRED_BAR_SHARE / GetLargestAmount(columns);
            double height = Math.Max(minimumHeight, columns.Max(column => GetColumnHeight(column, preferredScale)));
            double scale = GetScale(columns, height);
            double columnWidth = width / columns.Count;

            Dictionary<BudgetNodeKey, SankeyNodeLayout> nodes = [];
            ILookup<BudgetNodeKey, BudgetFlow> inflows = graph.Flows.ToLookup(flow => flow.Target);

            for (int column = 0; column < columns.Count; column++)
            {
                double nodeWidth = column == columns.Count - 1 ? columnWidth : columnWidth - LABEL_SPACING;
                List<double> centers = columns[column].ConvertAll(node => GetSourceCenter(inflows[node.Key], nodes, height));
                List<double> slots = columns[column].ConvertAll(node => GetSlotHeight(node, scale));
                double[] tops = Arrange(centers, slots, height);

                for (int i = 0; i < tops.Length; i++)
                {
                    BudgetNode node = columns[column][i];
                    double barHeight = GetThickness(node.YearlyAmount, scale);

                    nodes[node.Key] = new SankeyNodeLayout(
                        node, column * columnWidth, tops[i] + (slots[i] - barHeight) / 2, nodeWidth, barHeight);
                }
            }

            return new SankeyLayout(
                graph.Nodes.Select(node => nodes[node.Key]).ToList(), ArrangeFlows(graph.Flows, nodes, scale), height);
        }

        /// <summary>
        /// Finds the largest scale (height per amount) at which every column fits.
        /// </summary>
        private static double GetScale(List<List<BudgetNode>> columns, double height)
        {
            double minimum = 0;
            double maximum = height / GetLargestAmount(columns);

            for (int step = 0; step < SCALE_STEPS; step++)
            {
                double scale = (minimum + maximum) / 2;

                if (columns.TrueForAll(column => GetColumnHeight(column, scale) <= height))
                    minimum = scale;
                else
                    maximum = scale;
            }

            return minimum;
        }

        private static double GetLargestAmount(List<List<BudgetNode>> columns)
            => (double)columns.Max(column => column.Sum(node => node.YearlyAmount));

        private static double GetColumnHeight(List<BudgetNode> column, double scale)
            => column.Sum(node => GetSlotHeight(node, scale)) + (column.Count - 1) * NODE_SPACING;

        private static double GetSlotHeight(BudgetNode node, double scale)
            => Math.Max(LABEL_HEIGHT, GetThickness(node.YearlyAmount, scale));

        private static double GetThickness(decimal yearlyAmount, double scale)
            => Math.Max(MIN_THICKNESS, (double)yearlyAmount * scale);

        /// <summary>
        /// Gets the average center of the nodes the money comes from, or the center of the chart if there are none.
        /// </summary>
        private static double GetSourceCenter(
            IEnumerable<BudgetFlow> inflows, Dictionary<BudgetNodeKey, SankeyNodeLayout> nodes, double height)
        {
            decimal total = inflows.Sum(flow => flow.YearlyAmount);

            return total == 0
                ? height / 2
                : inflows.Sum(flow => nodes[flow.Source].CenterY * (double)(flow.YearlyAmount / total));
        }

        /// <summary>
        /// Moves the nodes of a column as close to their preferred center as possible without changing their order.
        /// </summary>
        /// <returns>The top of each slot.</returns>
        private static double[] Arrange(List<double> centers, List<double> slots, double height)
        {
            // Without the space the nodes above need, all that matters is that the positions don't decrease.
            double[] offsets = new double[slots.Count];

            for (int i = 1; i < slots.Count; i++)
                offsets[i] = offsets[i - 1] + slots[i - 1] + NODE_SPACING;

            List<(double Sum, int Count)> blocks = [];

            for (int i = 0; i < slots.Count; i++)
            {
                (double Sum, int Count) block = (centers[i] - slots[i] / 2 - offsets[i], 1);

                // Nodes that would overlap are moved together.
                while (blocks.Count > 0 && blocks[^1].Sum / blocks[^1].Count > block.Sum / block.Count)
                {
                    block = (block.Sum + blocks[^1].Sum, block.Count + blocks[^1].Count);
                    blocks.RemoveAt(blocks.Count - 1);
                }

                blocks.Add(block);
            }

            double freeSpace = Math.Max(0, height - offsets[^1] - slots[^1]);

            return [.. blocks
                .SelectMany(block => Enumerable.Repeat(Math.Clamp(block.Sum / block.Count, 0, freeSpace), block.Count))
                .Select((position, index) => position + offsets[index])];
        }

        /// <summary>
        /// Stacks the flows at both ends in the order of the nodes on the other side, so they cross as little as possible.
        /// </summary>
        private static IReadOnlyList<SankeyFlowLayout> ArrangeFlows(
            IReadOnlyList<BudgetFlow> flows, Dictionary<BudgetNodeKey, SankeyNodeLayout> nodes, double scale)
        {
            Dictionary<BudgetFlow, double> starts = Stack(flow => flow.Source, flow => flow.Target);
            Dictionary<BudgetFlow, double> ends = Stack(flow => flow.Target, flow => flow.Source);

            return flows.Select(flow => new SankeyFlowLayout(
                flow,
                nodes[flow.Source].X + BAR_WIDTH,
                starts[flow],
                GetThickness(flow.YearlyAmount, scale),
                nodes[flow.Target].X,
                ends[flow],
                GetThickness(flow.YearlyAmount, scale))).ToList();

            Dictionary<BudgetFlow, double> Stack(Func<BudgetFlow, BudgetNodeKey> getNode, Func<BudgetFlow, BudgetNodeKey> getOther)
            {
                Dictionary<BudgetFlow, double> positions = [];

                foreach (IGrouping<BudgetNodeKey, BudgetFlow> group in flows.GroupBy(getNode))
                {
                    double y = nodes[group.Key].Y;

                    foreach (BudgetFlow flow in group.OrderBy(flow => nodes[getOther(flow)].Y))
                    {
                        positions[flow] = y;
                        y += (double)flow.YearlyAmount * scale;
                    }
                }

                return positions;
            }
        }
    }
}
