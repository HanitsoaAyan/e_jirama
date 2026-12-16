namespace e_JIRAMA.Models;

public class ServicesViewModel
{
    public List<Coupure> Coupures { get; set; } = new();
    public List<ServiceJirama> Services { get; set; } = new();
    public List<Equipe> Equipes { get; set; } = new();
}