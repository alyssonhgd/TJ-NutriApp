using BlazorApp1.Data.Classes.Exame;

namespace BlazorApp1.Data.Models
{
    public static class DadosIniciaisIndicadores
    {

        public static List<GrupoIndicador> ObterGruposComIndicadores()
        {
            var grupos = new List<GrupoIndicador>();

            grupos.Add(new GrupoIndicador
            {
                Nome = "Hemograma",
                Indicadores = CriarIndicadores(
                    "Hemácias", "Hemoglobina", "Hematocrito", "VCM", "HCM", "RDW", "Leucocitos",
                    "Netrofilos Bastonetes", "Neutrófilos Segmentados", "Lindofocitos", "Monócitos",
                    "Eosinófilos", "Basofilos", "Plaquetas")
            });

            grupos.Add(new GrupoIndicador
            {
                Nome = "Hormonal",
                Indicadores = CriarIndicadores("Estradiol", "DIHIDROTESTOSTERONA", "Testosterona")
            });

            grupos.Add(new GrupoIndicador
            {
                Nome = "Musculo e Rins",
                Indicadores = CriarIndicadores("Ureia", "Creatinina", "TaxaFiltracao", "AcidoUrico", "CPK")
            });

            grupos.Add(new GrupoIndicador
            {
                Nome = "Tireóide",
                Indicadores = CriarIndicadores("TSH", "T3Livre", "T3Reverso", "T4Livre", "AntiTPO", "AntiTireoglobulina", "fosfatase alcalina")
            });

            grupos.Add(new GrupoIndicador
            {
                Nome = "Colesterol e Cardíaco",
                Indicadores = CriarIndicadores("Colesterol Total", "Colesterol HDL", "Colesterol VLDL", "Colesterol LDL", "Colesterol NÃO-HDL", "ApoA1", "ApoB", "ProteinaCReativa", "Homocisteina", "LDH", "pcr", "Homossisteina")
            });

            grupos.Add(new GrupoIndicador
            {
                Nome = "Perfil glicídico",
                Indicadores = CriarIndicadores("GlicemiaJejum", "HemoglobinaGlicada", "Insulina", "IndiceHoma")
            });

            grupos.Add(new GrupoIndicador
            {
                Nome = "Nutricional",
                Indicadores = CriarIndicadores("VitD", "VitB9", "VitB12", "VitA", "Selenio", "Zinco", "Magnesio", "Cobre", "Ferro", "Ferritina", "Transferrina", "IST")
            });

            grupos.Add(new GrupoIndicador
            {
                Nome = "Ossos",
                Indicadores = CriarIndicadores("Calcio", "PTH", "FosfataseAlcalina")
            });

            grupos.Add(new GrupoIndicador
            {
                Nome = "Fígado",
                Indicadores = CriarIndicadores("GGT", "TGP", "TGO", "Fibrinogênio", "Bilirrubinas")
            });

            return grupos;
        }

        private static List<Indicador> CriarIndicadores(params string[] nomes)
        {
            return nomes.Select(nome => new Indicador
            {
                Nome = nome,
                Unidade = string.Empty,
                ValorReferencia = string.Empty
            }).ToList();
        }
    }

   
}
