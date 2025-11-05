using System;
using System.Collections.Generic;

namespace Projeto._05._11._25.Models
{
    public class Aviso
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Conteudo { get; set; } = string.Empty;
        public string AutorNome { get; set; } = string.Empty;
        public string AutorCargo { get; set; } = string.Empty;
        public DateTime DataPublicacao { get; set; } = DateTime.Now;
        public string TagVisual { get; set; } = string.Empty;
        public bool TemImagem { get; set; } = false;
        public string ImagemUrl { get; set; } = string.Empty;

        public static List<Aviso> ObterAvisos()
        {
            return new List<Aviso>
            {
                new Aviso {
                    Id = 1,
                    Titulo = "Manutenção programada de elevador",
                    Conteudo = "Informamos que o elevador social passará por manutenção preventiva no dia 15/11, das 8h às 17h. Pedimos a compreensão de todos.",
                    AutorNome = "Maria Santos",
                    AutorCargo = "Síndica",
                    DataPublicacao = DateTime.Now.AddHours(-2),
                    TagVisual = "Manutenção",
                    TemImagem = true,
                    ImagemUrl = "https://cdn.pixabay.com/photo/2017/05/31/17/43/elevator-2366796_1280.jpg"
                },
                new Aviso {
                    Id = 2,
                    Titulo = "Reunião de Condomínio - 20/11",
                    Conteudo = "Convocamos todos os condôminos para a reunião ordinária que acontecerá no dia 20/11 às 19h no salão de festas. Pauta: aprovação de orçamento 2026 e reformas.",
                    AutorNome = "João Oliveira",
                    AutorCargo = "Gestor",
                    DataPublicacao = DateTime.Now.AddDays(-1),
                    TagVisual = "Evento",
                    TemImagem = true,
                    ImagemUrl = "https://cdn.pixabay.com/photo/2016/02/19/11/19/meeting-1205150_1280.jpg"
                },
                new Aviso {
                    Id = 3,
                    Titulo = "Troca de Senha do Wi-Fi",
                    Conteudo = "Para maior segurança, a senha da rede Wi-Fi das áreas comuns será alterada em 10/11. A nova senha será informada por e-mail e no mural físico.",
                    AutorNome = "Administração",
                    AutorCargo = "Gestor",
                    DataPublicacao = DateTime.Now.AddMinutes(-45),
                    TagVisual = "Aviso",
                    TemImagem = true,
                    ImagemUrl = "https://cdn.pixabay.com/photo/2016/03/27/19/46/wifi-1284823_1280.jpg"
                },
                new Aviso {
                    Id = 4,
                    Titulo = "Limpeza de Piscina",
                    Conteudo = "A piscina do condomínio será limpa na próxima terça-feira das 9h às 12h.",
                    AutorNome = "Maria Santos",
                    AutorCargo = "Síndica",
                    DataPublicacao = DateTime.Now.AddDays(-5),
                    TagVisual = "Manutenção",
                    TemImagem = true,
                    ImagemUrl = "https://cdn.pixabay.com/photo/2016/08/07/16/46/swimming-pool-1575930_1280.jpg"
                },
                new Aviso {
                    Id = 5,
                    Titulo = "Novo Portão Eletrônico",
                    Conteudo = "O portão eletrônico do estacionamento será substituído na próxima semana para maior segurança.",
                    AutorNome = "João Oliveira",
                    AutorCargo = "Gestor",
                    DataPublicacao = DateTime.Now.AddDays(-10),
                    TagVisual = "Aviso",
                    TemImagem = true,
                    ImagemUrl = "https://cdn.pixabay.com/photo/2016/09/06/23/13/garage-door-1648701_1280.jpg"
                }
            };
        }
    }
}
