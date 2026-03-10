# BotGraficoTrader

Aplicação desktop desenvolvida em **C# com Windows Forms** para captura automática de imagens de gráficos na tela.

O sistema realiza capturas periódicas de uma área específica do monitor, salvando os prints automaticamente para posterior análise.

---

## Tecnologias utilizadas

- C#
- .NET
- Windows Forms
- System.Drawing
- Win32 API (user32.dll)
- Automação de captura de tela

---

## Funcionalidades

- Captura automática de área específica da tela
- Captura manual de gráfico
- Salvamento automático das imagens
- Controle de início e parada da captura
- Captura baseada em tempo (timer)

---

## Como funciona

O sistema define uma área fixa da tela onde o gráfico está localizado e realiza capturas periódicas dessa região, salvando as imagens automaticamente em um diretório local.

Isso pode ser utilizado para:

- análise de gráficos
- coleta de dados visuais
- estudos de comportamento de mercado

---

## Estrutura do projeto

- `frmPrincipal.cs` — lógica principal da aplicação
- `Program.cs` — ponto de entrada da aplicação
- timers para captura automática
- rotinas de captura de tela com `Graphics.CopyFromScreen`

---

## Objetivo do projeto

Projeto desenvolvido para estudo de:

- automação em aplicações desktop
- manipulação de imagens em C#
- captura de tela via código
- integração com análise posterior de gráficos

---

## Autor

Kenny Brisola

Software Developer  
C# | .NET | SQL Server | Python | Automação | APIs