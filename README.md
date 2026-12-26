# 🤖 Automação de LEDs com Arduino

Projeto acadêmico em grupo desenvolvido durante a disciplina de Prática de Programação, com o objetivo de controlar oito dispositivos (LEDs) por meio de um Arduino integrado a uma aplicação em C#.

## 💡 Sobre o projeto

O sistema permite controlar individualmente oito LEDs, além de executar comandos de automação, como ligar todos, desligar todos, alarme e sequência de iluminação.

A comunicação entre a aplicação e o Arduino acontece por meio de uma porta serial, utilizando um byte para representar o estado dos oito LEDs.

O circuito foi desenvolvido e testado em ambiente de simulação utilizando o SimulIDE.

## ⚙️ Funcionalidades

- Controle individual de oito LEDs.
- Comando para ligar todos os LEDs.
- Comando para desligar todos os LEDs.
- Modo alarme, com alternância dos LEDs.
- Modo sequencial, com iluminação progressiva.
- Comunicação serial entre C# e Arduino.
- Registro das ações em banco de dados, com data, hora, dispositivo e ação.

## 🛠️ Tecnologias e ferramentas

- C#
- Windows Forms
- Arduino IDE
- C++ (programação do Arduino)
- SimulIDE
- Comunicação serial
- Microsoft Access

## 🔌 Comunicação serial

A comunicação utiliza velocidade de 9600 baud e um byte para representar o estado dos oito LEDs.

Cada bit corresponde a um LED, permitindo controlar todos os dispositivos por meio de um único valor.

Exemplos:
- `0`: todos os LEDs desligados.
- `1`: somente o LED 1 ligado.
- `3`: LEDs 1 e 2 ligados.
- `255`: todos os LEDs ligados.

## 👩‍💻 Minha participação

Minha contribuição no projeto foi concentrada na parte de simulação do hardware e programação do Arduino, incluindo:

- Montagem e configuração do circuito no SimulIDE.
- Programação do Arduino IDE.
- Configuração do controle dos oito LEDs.
- Testes da comunicação serial e do recebimento dos comandos.

## 🎥 Demonstração

Vídeo demonstrativo do funcionamento do projeto:

https://youtu.be/eKY1-wJ-0ww

## 📚 Contexto acadêmico

Projeto desenvolvido em grupo como desafio prático da disciplina de Prática de Programação, no curso de Sistemas de Informação.
