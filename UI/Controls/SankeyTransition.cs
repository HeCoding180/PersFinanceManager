using PersFinanceManager.Models.Dashboard;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Moves the parts of a <see cref="SankeyChart"/> from one layout to another one. New nodes grow out of the node
    /// their money comes from.
    /// </summary>
    public sealed class SankeyTransition
    {
        private readonly SankeyLayout _from;
        private readonly SankeyLayout _to;
        private readonly Dictionary<BudgetNodeKey, SankeyNodeLayout> _starts;
        private readonly Dictionary<BudgetNodeKey, SankeyNodeLayout> _ends;

        /// <summary>
        /// Creates a transition.
        /// </summary>
        /// <param name="from">The layout that is displayed currently. This can be the result of another transition.</param>
        /// <param name="to">The layout to display at the end.</param>
        public SankeyTransition(SankeyLayout from, SankeyLayout to)
        {
            _from = from;
            _to = to;
            _starts = from.Nodes.ToDictionary(node => node.Node.Key);
            _ends = to.Nodes.ToDictionary(node => node.Node.Key);

            ILookup<BudgetNodeKey, SankeyFlowLayout> inflows = to.Flows.ToLookup(flow => flow.Flow.Target);

            // The sources are always further left, so their start is known already.
            foreach (SankeyNodeLayout node in to.Nodes.OrderBy(node => node.X).Where(node => !_starts.ContainsKey(node.Node.Key)))
                _starts[node.Node.Key] = GetStart(node, inflows[node.Node.Key].MaxBy(flow => flow.StartThickness));
        }

        /// <summary>
        /// Gets the layout at a certain time.
        /// </summary>
        /// <param name="progress">Progress of the transition (0 to 1).</param>
        public SankeyLayout GetLayout(double progress)
        {
            if (progress >= 1)
                return _to;

            HashSet<BudgetFlow> existingFlows = [.. _from.Flows.Select(flow => flow.Flow)];
            Dictionary<BudgetNodeKey, SankeyNodeLayout> nodes = _to.Nodes.ToDictionary(
                node => node.Node.Key, node => Interpolate(_starts[node.Node.Key], node, progress));

            return _to with
            {
                Nodes = nodes.Values.ToList(),
                Flows = _to.Flows.Select(flow => Attach(
                    flow, nodes[flow.Flow.Source], nodes[flow.Flow.Target],
                    existingFlows.Contains(flow.Flow) ? 1 : progress)).ToList(),
                Height = Interpolate(_from.Height, _to.Height, progress)
            };
        }

        private SankeyNodeLayout GetStart(SankeyNodeLayout node, SankeyFlowLayout? inflow)
        {
            // Nodes without a source are the first ones, so there is nothing to grow from.
            if (inflow is null)
                return node with { Opacity = 0 };

            SankeyNodeLayout source = _starts[inflow.Flow.Source];
            SankeyNodeLayout sourceEnd = _ends[inflow.Flow.Source];

            return node with
            {
                X = source.X,
                Y = Scale(inflow.StartY, sourceEnd, source),
                Height = inflow.StartThickness * source.Height / sourceEnd.Height,
                Opacity = 0
            };
        }

        /// <summary>
        /// Moves both ends of a flow to the current position of its nodes.
        /// </summary>
        private SankeyFlowLayout Attach(SankeyFlowLayout flow, SankeyNodeLayout source, SankeyNodeLayout target, double opacity)
        {
            SankeyNodeLayout sourceEnd = _ends[flow.Flow.Source];
            SankeyNodeLayout targetEnd = _ends[flow.Flow.Target];

            return flow with
            {
                StartX = source.X + SankeyLayout.BAR_WIDTH,
                StartY = Scale(flow.StartY, sourceEnd, source),
                StartThickness = flow.StartThickness * source.Height / sourceEnd.Height,
                EndX = Math.Max(target.X, source.X + SankeyLayout.BAR_WIDTH),
                EndY = Scale(flow.EndY, targetEnd, target),
                EndThickness = flow.EndThickness * target.Height / targetEnd.Height,
                Opacity = opacity
            };
        }

        /// <summary>
        /// Converts a vertical position on a node to the same position on another layout of this node.
        /// </summary>
        private static double Scale(double y, SankeyNodeLayout from, SankeyNodeLayout to)
            => to.Y + (y - from.Y) * to.Height / from.Height;

        private static SankeyNodeLayout Interpolate(SankeyNodeLayout from, SankeyNodeLayout to, double progress)
            => to with
            {
                X = Interpolate(from.X, to.X, progress),
                Y = Interpolate(from.Y, to.Y, progress),
                Height = Interpolate(from.Height, to.Height, progress),
                Opacity = Interpolate(from.Opacity, to.Opacity, progress)
            };

        private static double Interpolate(double from, double to, double progress) => from + (to - from) * progress;
    }
}
