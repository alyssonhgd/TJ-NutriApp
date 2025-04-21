namespace BlazorApp1.Data.Classes.Exame
{
    public static class GrupoIndicadoresData
    {
        public static List<GrupoIndicador> Default()
        {
            return new List<GrupoIndicador>
        {
            new GrupoIndicador
            {
                Nome = "Hemograma",
                Indicadores = new List<Indicador>
                {
                    new() { Nome = "Hemácias", Unidade = "" },
                    new() { Nome = "Hemoglobina", Unidade = "" },
                    new() { Nome = "Hematócrito", Unidade = "" },
                    new() { Nome = "VCM", Unidade = "" },
                    new() { Nome = "HCM", Unidade = "" },
                    new() { Nome = "RDW", Unidade = "" },
                    new() { Nome = "Leucócitos", Unidade = "" },
                    new() { Nome = "Neutrófilos Bastonetes", Unidade = "" },
                    new() { Nome = "Neutrófilos Segmentados", Unidade = "" },
                    new() { Nome = "Linfócitos", Unidade = "" },
                    new() { Nome = "Monócitos", Unidade = "" },
                    new() { Nome = "Eosinófilos", Unidade = "" },
                    new() { Nome = "Basófilos", Unidade = "" },
                    new() { Nome = "Plaquetas", Unidade = "" }
                }
            },
            new GrupoIndicador
            {
                Nome = "Hormonal",
                Indicadores = new List<Indicador>
                {
                    new() { Nome = "Estradiol", Unidade = "" },
                    new() { Nome = "DIHIDROTESTOSTERONA", Unidade = "" },
                    new() { Nome = "Testosterona", Unidade = "" }
                }
            },
            new GrupoIndicador
            {
                Nome = "Músculo e Rins",
                Indicadores = new List<Indicador>
                {
                    new() { Nome = "Ureia", Unidade = "" },
                    new() { Nome = "Creatinina", Unidade = "" },
                    new() { Nome = "TaxaFiltracao", Unidade = "" },
                    new() { Nome = "Ácido Úrico", Unidade = "" },
                    new() { Nome = "CPK", Unidade = "" }
                }
            },
            new GrupoIndicador
            {
                Nome = "Tireóide",
                Indicadores = new List<Indicador>
                {
                    new() { Nome = "TSH", Unidade = "" },
                    new() { Nome = "T3 Livre", Unidade = "" },
                    new() { Nome = "T3 Reverso", Unidade = "" },
                    new() { Nome = "T4 Livre", Unidade = "" },
                    new() { Nome = "Anti-TPO", Unidade = "" },
                    new() { Nome = "Anti-Tireoglobulina", Unidade = "" },
                    new() { Nome = "Fosfatase Alcalina", Unidade = "" }
                }
            },
            new GrupoIndicador
            {
                Nome = "Colesterol e Cardíaco",
                Indicadores = new List<Indicador>
                {
                    new() { Nome = "Colesterol Total", Unidade = "" },
                    new() { Nome = "Colesterol HDL", Unidade = "" },
                    new() { Nome = "Colesterol VLDL", Unidade = "" },
                    new() { Nome = "Colesterol LDL", Unidade = "" },
                    new() { Nome = "Colesterol NÃO-HDL", Unidade = "" },
                    new() { Nome = "ApoA1", Unidade = "" },
                    new() { Nome = "ApoB", Unidade = "" },
                    new() { Nome = "Proteína C Reativa", Unidade = "" },
                    new() { Nome = "Homocisteína", Unidade = "" },
                    new() { Nome = "LDH", Unidade = "" },
                    new() { Nome = "PCR", Unidade = "" },
                    new() { Nome = "Homossisteína", Unidade = "" }
                }
            },
            new GrupoIndicador
            {
                Nome = "Perfil Glicídico",
                Indicadores = new List<Indicador>
                {
                    new() { Nome = "Glicemia Jejum", Unidade = "" },
                    new() { Nome = "Hemoglobina Glicada", Unidade = "" },
                    new() { Nome = "Insulina", Unidade = "" },
                    new() { Nome = "Índice Homa", Unidade = "" }
                }
            },
            new GrupoIndicador
            {
                Nome = "Nutricional",
                Indicadores = new List<Indicador>
                {
                    new() { Nome = "Vitamina D", Unidade = "" },
                    new() { Nome = "Vitamina B9", Unidade = "" },
                    new() { Nome = "Vitamina B12", Unidade = "" },
                    new() { Nome = "Vitamina A", Unidade = "" },
                    new() { Nome = "Selênio", Unidade = "" },
                    new() { Nome = "Zinco", Unidade = "" },
                    new() { Nome = "Magnésio", Unidade = "" },
                    new() { Nome = "Cobre", Unidade = "" },
                    new() { Nome = "Ferro", Unidade = "" },
                    new() { Nome = "Ferritina", Unidade = "" },
                    new() { Nome = "Transferrina", Unidade = "" },
                    new() { Nome = "IST", Unidade = "" }
                }
            },
            new GrupoIndicador
            {
                Nome = "Ossos",
                Indicadores = new List<Indicador>
                {
                    new() { Nome = "Cálcio", Unidade = "" },
                    new() { Nome = "PTH", Unidade = "" },
                    new() { Nome = "Fosfatase Alcalina", Unidade = "" }
                }
            },
            new GrupoIndicador
            {
                Nome = "Fígado",
                Indicadores = new List<Indicador>
                {
                    new() { Nome = "GGT", Unidade = "" },
                    new() { Nome = "TGP", Unidade = "" },
                    new() { Nome = "TGO", Unidade = "" },
                    new() { Nome = "Fibrinogênio", Unidade = "" },
                    new() { Nome = "Bilirrubinas", Unidade = "" }
                }
            }
        };
        }
    }

}
