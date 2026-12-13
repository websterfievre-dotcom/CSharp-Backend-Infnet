/* AT1 — Exercício 12: Formatos de exibição de contatos
 * Enunciado: Interface IContatoFormatter, classe base virtual e três subclasses para Markdown, tabela e texto puro; persistência contatos.txt.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte7;

internal class TabelaFormatter : ContatoFormatter { public override void ExibirContatos(List<Contato> contatos) { Console.WriteLine($"| {"Nome",-20} | {"Telefone",-17} | {"Email",-25} |"); foreach (Contato c in contatos) Console.WriteLine($"| {c.Nome,-20} | {c.Telefone,-17} | {c.Email,-25} |"); } }
