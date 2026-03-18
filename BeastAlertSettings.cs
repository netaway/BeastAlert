using ExileCore.Shared.Attributes;
using ExileCore.Shared.Interfaces;
using ExileCore.Shared.Nodes;

namespace BeastAlert;

public class BeastAlertSettings : ISettings
{
    public ToggleNode Enable { get; set; } = new ToggleNode(true);

    [Menu("Liga (ex: Mirage, Standard)")]
    public TextNode League { get; set; } = new TextNode("Mirage");

    [Menu("Preço mínimo para alerta (chaos)")]
    public RangeNode<int> MinPrice { get; set; } = new RangeNode<int>(10, 1, 500);

    [Menu("Raio de detecção (unidades)")]
    public RangeNode<int> DetectionRadius { get; set; } = new RangeNode<int>(80, 10, 200);

    [Menu("Transparência da janela (0=invisível, 100=sólido)")]
    public RangeNode<int> WindowAlpha { get; set; } = new RangeNode<int>(85, 0, 100);

    [Menu("Som ao detectar nova beast")]
    public ToggleNode PlaySound { get; set; } = new ToggleNode(true);

    [Menu("Frequência do beep (Hz)")]
    public RangeNode<int> BeepFrequency { get; set; } = new RangeNode<int>(800, 200, 3000);

    [Menu("Duração do beep (ms)")]
    public RangeNode<int> BeepDuration { get; set; } = new RangeNode<int>(300, 50, 1000);
}
