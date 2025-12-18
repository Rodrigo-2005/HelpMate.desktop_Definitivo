ARQUIVO README.txt

PASSO A PASSO PARA RODAR O APLICATIVO DESKTOP HelpMate.

1-) Descrição do Projeto:
O HelpMate é um sistema de Help Desk desenvolvido em C# (.NET Windows Forms), com integração ao SQL Server LocalDB.
O sistema permite abertura, acompanhamento, reabertura e finalização de chamados entre usuários e agentes de suporte.

2-) Requisitos para Execução:
Para rodar corretamente, é necessário ter instalado:

- Visual Studio 2022 (ou superior)

- .NET 8.0 Desktop Runtime

- SQL Server LocalDB (instalado automaticamente com o Visual Studio)

OPS: Se o SQL Server LocalDB não estiver instalado, faça os seguintes passos:

Aperte as teclas: Windows + R
Digite cmd
Nisso vai abrir o prompt de comando
no prompt de comando copie e cole os seguintes códigos(Um por vez):

sqllocaldb create "MSSQLLocalDB"
sqllocaldb start "MSSQLLocalDB"

Nisso siga os próximos passos:

3-) Baixe o zip da Pasta HelpMate.desktop

4-) Abra o SSMS

Conecte-se na instância ou digite na área do servidor: (localdb)\MSSQLLocalDB


Após se conectar, vá em arquivo --> Abrir --> arquivo, vá na pasta descompactada chamada HelpMate.desktop, abra novamente o HelpMate.desktop pois tem duas pastas com o mesmo nome;
Nisso abra a pasta DataBase e abra o arquivo HelpMateDB_Full.sql

Execute o arquivo HelpMateDB_Full.sql apertando a tecla F5, nisso vai criar toda a estrutura do banco de dados.

Agora no Visual Studio, abra o arquivo HelpMate.desktop.sln.

E precione F5 para executar o aplicativo.

Ao iniciar o aplicativo, use os logins abaixo para acessar cada tipo de usuario:

Role                            User                Senha
Administrador:	ADM001	      Admin@123
Agente	                  AGT001	      Agent@123
Usuário	                  USR002	      User@123
