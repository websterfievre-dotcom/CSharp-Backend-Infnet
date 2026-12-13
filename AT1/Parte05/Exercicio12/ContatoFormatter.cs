/* AT1 — Exercício 12: Formatos de exibição de contatos
 * Enunciado: Interface IContatoFormatter, classe base virtual e três subclasses para Markdown, tabela e texto puro; persistência contatos.txt.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte7;

internal class ContatoFormatter : IContatoFormatter { public virtual void ExibirContatos(List<Contato> contatos) { foreach (Contato c in contatos) Console.WriteLine($"{c.Nome} - {c.Telefone} - {c.Email}"); } }
