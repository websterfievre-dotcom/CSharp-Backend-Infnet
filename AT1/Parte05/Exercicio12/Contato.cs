/* AT1 — Exercício 12: Formatos de exibição de contatos
 * Enunciado: Interface IContatoFormatter, classe base virtual e três subclasses para Markdown, tabela e texto puro; persistência contatos.txt.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte7;

internal class Contato { public string Nome {get;set;} public string Telefone {get;set;} public string Email {get;set;} public Contato(string nome,string telefone,string email) { Nome=nome; Telefone=telefone; Email=email; } }
