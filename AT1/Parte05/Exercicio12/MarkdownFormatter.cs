/* AT1 — Exercício 12: Formatos de exibição de contatos
 * Enunciado: Interface IContatoFormatter, classe base virtual e três subclasses para Markdown, tabela e texto puro; persistência contatos.txt.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte7;

internal class MarkdownFormatter : ContatoFormatter { public override void ExibirContatos(List<Contato> contatos) { Console.WriteLine("## Lista de Contatos"); foreach (Contato c in contatos) Console.WriteLine($"- **Nome:** {c.Nome}\n  - Telefone: {c.Telefone}\n  - Email: {c.Email}"); } }
