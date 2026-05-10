-- =====================================================================
-- TorinOS — Dados de Teste
-- PostgreSQL 13+
--
-- Gera dados fictícios para testar paginação, filtros e performance.
-- ATENÇÃO: Execute em banco de desenvolvimento/testes apenas.
-- Pré-requisito: database.sql já executado.
--
-- O script é seguro para reexecução:
--   - Clientes e usuários usam ON CONFLICT DO NOTHING no documento/login.
--   - OS, itens e histórico só são inseridos se o volume for insuficiente.
-- =====================================================================


-- =====================================================================
-- 1. USUÁRIOS (5 adicionais — senha "admin" para todos)
-- =====================================================================
INSERT INTO usuarios (nome, login, senha_hash, is_admin, ativo) VALUES
('Carla Mendonça',  'carla',    'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', FALSE, TRUE),
('Diego Tavares',   'diego',    'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', FALSE, TRUE),
('Fernanda Lopes',  'fernanda', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', FALSE, TRUE),
('Gustavo Ramos',   'gustavo',  'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', TRUE,  TRUE),
('Helena Martins',  'helena',   'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', FALSE, FALSE)
ON CONFLICT (login) DO NOTHING;


-- =====================================================================
-- 2. SERVIÇOS (20 registros)
-- =====================================================================
INSERT INTO servicos (nome, descricao, codigo_interno, unidade_medida, valor_base, percentual_imposto, ativo) VALUES
('Consultoria em TI',          'Análise e consultoria de infraestrutura de TI',         'SRV001', 'hora',   180.00, 15.00, TRUE),
('Desenvolvimento de Software', 'Desenvolvimento de sistemas sob demanda',               'SRV002', 'hora',   220.00, 15.00, TRUE),
('Suporte Técnico',             'Atendimento e resolução de incidentes',                 'SRV003', 'hora',   120.00, 10.00, TRUE),
('Instalação de Redes',         'Cabeamento estruturado e configuração de redes',        'SRV004', 'hora',   150.00, 10.00, TRUE),
('Manutenção Preventiva',       'Manutenção programada de equipamentos e servidores',    'SRV005', 'visita', 350.00, 10.00, TRUE),
('Desenvolvimento Web',         'Criação de sites, portais e aplicações web',            'SRV006', 'hora',   200.00, 15.00, TRUE),
('Treinamento Técnico',         'Capacitação técnica de equipes corporativas',           'SRV007', 'hora',   160.00, 12.00, TRUE),
('Análise de Requisitos',       'Levantamento e documentação de requisitos de sistemas', 'SRV008', 'hora',   190.00, 15.00, TRUE),
('Gerenciamento de Projetos',   'Gestão e acompanhamento de projetos de TI',             'SRV009', 'hora',   210.00, 15.00, TRUE),
('Segurança da Informação',     'Análise e implementação de políticas de segurança',     'SRV010', 'hora',   280.00, 15.00, TRUE),
('Administração de Banco',      'Modelagem, tuning e administração de bancos de dados',  'SRV011', 'hora',   200.00, 15.00, TRUE),
('DevOps e Cloud',              'Configuração e gestão de infraestrutura em nuvem',      'SRV012', 'hora',   240.00, 15.00, TRUE),
('UX/UI Design',                'Design de interfaces e experiência do usuário',         'SRV013', 'hora',   170.00, 12.00, TRUE),
('Auditoria de TI',             'Auditoria de sistemas, processos e conformidade',       'SRV014', 'hora',   300.00, 15.00, TRUE),
('Integração de Sistemas',      'Desenvolvimento de APIs e integrações entre sistemas',  'SRV015', 'hora',   230.00, 15.00, TRUE),
('Suporte Remoto',              'Atendimento remoto via acesso seguro',                  'SRV016', 'hora',    90.00, 10.00, TRUE),
('Backup e Recuperação',        'Configuração e gestão de políticas de backup',          'SRV017', 'hora',   140.00, 10.00, TRUE),
('Licenciamento de Software',   'Gestão de licenças e adequação de compliance',          'SRV018', 'hora',   120.00,  5.00, TRUE),
('Virtualização',               'Implantação de ambientes virtualizados (VMware/Hyper-V)','SRV019','hora',  220.00, 15.00, FALSE),
('Monitoramento de Sistemas',   'Configuração de alertas e dashboards de monitoramento', 'SRV020', 'hora',   180.00, 10.00, TRUE);


-- =====================================================================
-- 3. CLIENTES (120 registros — 70 Pessoa Física, 50 Pessoa Jurídica)
--    10 inativos distribuídos entre ambos os tipos.
-- =====================================================================
INSERT INTO clientes (nome, documento, tipo, email, telefone, data_cadastro, ativo) VALUES
-- Pessoa Física (001–070)
('Ana Paula Ferreira',       '001.234.567-01', 'Fisica', 'ana.ferreira@email.com',      '(11) 99001-1001', '2023-01-10', TRUE),
('Bruno Henrique Costa',     '002.345.678-02', 'Fisica', 'bruno.costa@gmail.com',       '(11) 98002-2002', '2023-01-22', TRUE),
('Camila Santos Oliveira',   '003.456.789-03', 'Fisica', 'camila.santos@outlook.com',   '(21) 97003-3003', '2023-02-05', TRUE),
('Daniel Lima Pereira',      '004.567.890-04', 'Fisica', 'daniel.lima@email.com',       '(21) 96004-4004', '2023-02-18', TRUE),
('Elisa Rodrigues Alves',    '005.678.901-05', 'Fisica', 'elisa.rodrigues@gmail.com',   '(31) 95005-5005', '2023-03-01', TRUE),
('Felipe Nascimento Silva',  '006.789.012-06', 'Fisica', 'felipe.nascimento@email.com', '(31) 94006-6006', '2023-03-15', TRUE),
('Gabriela Gomes Martins',   '007.890.123-07', 'Fisica', 'gabriela.gomes@outlook.com',  '(41) 93007-7007', '2023-04-02', TRUE),
('Henrique Barbosa Ribeiro', '008.901.234-08', 'Fisica', 'henrique.barbosa@email.com',  '(41) 92008-8008', '2023-04-20', TRUE),
('Isabela Carvalho Castro',  '009.012.345-09', 'Fisica', 'isabela.carvalho@gmail.com',  '(51) 91009-9009', '2023-05-07', TRUE),
('João Victor Nunes Mendes', '010.123.456-10', 'Fisica', 'joao.nunes@email.com',        '(51) 90010-0010', '2023-05-23', TRUE),
('Karina Araújo Souza',      '011.234.567-11', 'Fisica', 'karina.araujo@gmail.com',     '(61) 99011-1011', '2023-06-08', TRUE),
('Leonardo Melo Freitas',    '012.345.678-12', 'Fisica', 'leonardo.melo@outlook.com',   '(61) 98012-2012', '2023-06-25', TRUE),
('Mariana Vieira Cardoso',   '013.456.789-13', 'Fisica', 'mariana.vieira@email.com',    '(71) 97013-3013', '2023-07-11', TRUE),
('Nicolas Teixeira Moura',   '014.567.890-14', 'Fisica', 'nicolas.teixeira@gmail.com',  '(71) 96014-4014', '2023-07-28', TRUE),
('Olívia Pinto Cunha',       '015.678.901-15', 'Fisica', 'olivia.pinto@email.com',      '(81) 95015-5015', '2023-08-14', TRUE),
('Pedro Ramos Cavalcante',   '016.789.012-16', 'Fisica', 'pedro.ramos@outlook.com',     '(81) 94016-6016', '2023-08-30', TRUE),
('Quezia Azevedo Leal',      '017.890.123-17', 'Fisica', 'quezia.azevedo@gmail.com',    '(85) 93017-7017', '2023-09-16', TRUE),
('Rodrigo Santana Borges',   '018.901.234-18', 'Fisica', 'rodrigo.santana@email.com',   '(85) 92018-8018', '2023-10-03', TRUE),
('Sandra Nogueira Campos',   '019.012.345-19', 'Fisica', 'sandra.nogueira@outlook.com', '(92) 91019-9019', '2023-10-19', TRUE),
('Thiago Correia Pacheco',   '020.123.456-20', 'Fisica', 'thiago.correia@gmail.com',    '(92) 90020-0020', '2023-11-05', TRUE),
('Úrsula Fonseca Monteiro',  '021.234.567-21', 'Fisica', 'ursula.fonseca@email.com',    '(11) 99021-1021', '2023-11-22', TRUE),
('Vinícius Moreira Salles',  '022.345.678-22', 'Fisica', 'vinicius.moreira@gmail.com',  '(11) 98022-2022', '2023-12-08', TRUE),
('Wanda Brito Lacerda',      '023.456.789-23', 'Fisica', 'wanda.brito@outlook.com',     '(21) 97023-3023', '2023-12-25', TRUE),
('Ximena Dias Rocha',        '024.567.890-24', 'Fisica', 'ximena.dias@email.com',       '(21) 96024-4024', '2024-01-10', TRUE),
('Yuri Esteves Queiroz',     '025.678.901-25', 'Fisica', 'yuri.esteves@gmail.com',      '(31) 95025-5025', '2024-01-27', TRUE),
('Zélia Macedo Torres',      '026.789.012-26', 'Fisica', 'zelia.macedo@email.com',      '(31) 94026-6026', '2024-02-13', TRUE),
('Alexandre Peixoto Viana',  '027.890.123-27', 'Fisica', 'alexandre.peixoto@gmail.com', '(41) 93027-7027', '2024-02-28', TRUE),
('Bruna Farias Andrade',     '028.901.234-28', 'Fisica', 'bruna.farias@outlook.com',    '(41) 92028-8028', '2024-03-15', TRUE),
('Caio Duarte Resende',      '029.012.345-29', 'Fisica', 'caio.duarte@email.com',       '(51) 91029-9029', '2024-04-01', TRUE),
('Débora Siqueira Ávila',    '030.123.456-30', 'Fisica', 'debora.siqueira@gmail.com',   '(51) 90030-0030', '2024-04-18', TRUE),
('Eduardo Lins Vasquez',     '031.234.567-31', 'Fisica', 'eduardo.lins@email.com',      '(61) 99031-1031', '2024-05-05', TRUE),
('Flávia Guimarães Hora',    '032.345.678-32', 'Fisica', 'flavia.guimaraes@gmail.com',  '(61) 98032-2032', '2024-05-22', TRUE),
('Gilberto Medeiros Paiva',  '033.456.789-33', 'Fisica', 'gilberto.medeiros@email.com', '(71) 97033-3033', '2024-06-08', TRUE),
('Heloise Muniz Bezerra',    '034.567.890-34', 'Fisica', 'heloise.muniz@outlook.com',   '(71) 96034-4034', '2024-06-25', TRUE),
('Ivan Cordeiro Leite',      '035.678.901-35', 'Fisica', 'ivan.cordeiro@gmail.com',     '(81) 95035-5035', '2024-07-11', TRUE),
('Juliana Bastos Chaves',    '036.789.012-36', 'Fisica', 'juliana.bastos@email.com',    '(81) 94036-6036', '2024-07-28', TRUE),
('Kevin Falcão Drummond',    '037.890.123-37', 'Fisica', 'kevin.falcao@gmail.com',      '(85) 93037-7037', '2024-08-14', TRUE),
('Larissa Primo Valente',    '038.901.234-38', 'Fisica', 'larissa.primo@outlook.com',   '(85) 92038-8038', '2024-08-30', TRUE),
('Marcos Aurélio Neto',      '039.012.345-39', 'Fisica', 'marcos.aurelio@email.com',    '(92) 91039-9039', '2024-09-16', TRUE),
('Natália Coutinho Xavier',  '040.123.456-40', 'Fisica', 'natalia.coutinho@gmail.com',  '(92) 90040-0040', '2024-10-03', TRUE),
('Otávio Serrano Maia',      '041.234.567-41', 'Fisica', 'otavio.serrano@email.com',    '(11) 99041-1041', '2024-10-20', TRUE),
('Patrícia Sobral Cunha',    '042.345.678-42', 'Fisica', 'patricia.sobral@gmail.com',   '(11) 98042-2042', '2024-11-06', TRUE),
('Quintino Albuquerque',     '043.456.789-43', 'Fisica', 'quintino.alb@outlook.com',    '(21) 97043-3043', '2024-11-23', TRUE),
('Renata Vilela Luz',        '044.567.890-44', 'Fisica', 'renata.vilela@email.com',     '(21) 96044-4044', '2024-12-10', TRUE),
('Sérgio Magalhães Porto',   '045.678.901-45', 'Fisica', 'sergio.magalhaes@gmail.com',  '(31) 95045-5045', '2024-12-27', TRUE),
('Talita Evangelista Cruz',  '046.789.012-46', 'Fisica', 'talita.evangelista@email.com','(31) 94046-6046', '2025-01-13', TRUE),
('Ulisses Sampaio Fontes',   '047.890.123-47', 'Fisica', 'ulisses.sampaio@gmail.com',   '(41) 93047-7047', '2025-01-30', TRUE),
('Vera Lúcia Bonfim',        '048.901.234-48', 'Fisica', 'vera.bonfim@outlook.com',     '(41) 92048-8048', '2025-02-16', TRUE),
('Wagner Abreu Silveira',    '049.012.345-49', 'Fisica', 'wagner.abreu@email.com',      '(51) 91049-9049', '2025-03-05', TRUE),
('Xuxa Barreto Pinheiro',    '050.123.456-50', 'Fisica', 'xuxa.barreto@gmail.com',      '(51) 90050-0050', '2025-03-22', TRUE),
('Yolanda Braga Matos',      '051.234.567-51', 'Fisica', 'yolanda.braga@email.com',     '(61) 99051-1051', '2025-04-08', TRUE),
('Zanele Ferraz Tosta',      '052.345.678-52', 'Fisica', 'zanele.ferraz@gmail.com',     '(61) 98052-2052', '2025-04-25', TRUE),
('Adriano Pessoa Gandra',    '053.456.789-53', 'Fisica', 'adriano.pessoa@outlook.com',  '(71) 97053-3053', '2025-05-12', TRUE),
('Bianca Teles Fontoura',    '054.567.890-54', 'Fisica', 'bianca.teles@email.com',      '(71) 96054-4054', '2025-05-28', TRUE),
('Cristiano Matos Severo',   '055.678.901-55', 'Fisica', 'cristiano.matos@gmail.com',   '(81) 95055-5055', '2025-06-14', TRUE),
('Denise Quaresma Leão',     '056.789.012-56', 'Fisica', 'denise.quaresma@email.com',   '(81) 94056-6056', '2025-07-01', TRUE),
('Emilio Rezende Braz',      '057.890.123-57', 'Fisica', 'emilio.rezende@gmail.com',    '(85) 93057-7057', '2025-07-18', TRUE),
('Fabiana Couto Rangel',     '058.901.234-58', 'Fisica', 'fabiana.couto@outlook.com',   '(85) 92058-8058', '2025-08-04', TRUE),
('Geraldo Assis Prado',      '059.012.345-59', 'Fisica', 'geraldo.assis@email.com',     '(92) 91059-9059', '2025-08-21', TRUE),
('Hildebrando Forte',        '060.123.456-60', 'Fisica', 'hildebrando.forte@gmail.com', '(92) 90060-0060', '2025-09-07', TRUE),
-- Pessoa Física inativa
('Irene Camargo Salgado',    '061.234.567-61', 'Fisica', 'irene.camargo@email.com',     '(11) 99061-1061', '2023-05-10', FALSE),
('Jéssica Wanderley Melo',   '062.345.678-62', 'Fisica', 'jessica.wanderley@gmail.com', '(11) 98062-2062', '2023-08-22', FALSE),
('Kleber Moraes Trajano',    '063.456.789-63', 'Fisica', 'kleber.moraes@outlook.com',   '(21) 97063-3063', '2024-01-15', FALSE),
('Lúcio Barros Chagas',      '064.567.890-64', 'Fisica', 'lucio.barros@email.com',      '(21) 96064-4064', '2024-06-30', FALSE),
('Mônica Faleiros Dias',      '065.678.901-65', 'Fisica', 'monica.faleiros@gmail.com',   '(31) 95065-5065', '2024-09-11', FALSE),
-- Pessoa Física ativa continuação
('Neymar Augusto Klein',     '066.789.012-66', 'Fisica', 'neymar.klein@email.com',      '(31) 94066-6066', '2025-01-05', TRUE),
('Orlanda Meireles Prata',   '067.890.123-67', 'Fisica', 'orlanda.meireles@gmail.com',  '(41) 93067-7067', '2025-02-19', TRUE),
('Paulo Afonso Estrela',     '068.901.234-68', 'Fisica', 'paulo.estrela@outlook.com',   '(41) 92068-8068', '2025-04-03', TRUE),
('Rita Cerqueira Daltro',    '069.012.345-69', 'Fisica', 'rita.cerqueira@email.com',    '(51) 91069-9069', '2025-06-17', TRUE),
('Soraia Bacelar Moutinho',  '070.123.456-70', 'Fisica', 'soraia.bacelar@gmail.com',    '(51) 90070-0070', '2025-08-30', TRUE),
-- Pessoa Jurídica (071–120)
('Acme Tecnologia Ltda',           '12.345.678/0001-01', 'Juridica', 'contato@acmetech.com.br',      '(11) 3001-1001', '2023-01-05', TRUE),
('Beta Sistemas S.A.',              '13.456.789/0001-02', 'Juridica', 'comercial@betasis.com.br',     '(11) 3002-2002', '2023-01-20', TRUE),
('Conecta Redes Ltda',              '14.567.890/0001-03', 'Juridica', 'suporte@conectaredes.net',     '(21) 3003-3003', '2023-02-08', TRUE),
('Delta Consultoria EIRELI',        '15.678.901/0001-04', 'Juridica', 'delta@deltacons.com.br',       '(21) 3004-4004', '2023-02-25', TRUE),
('Epsilon Software Ltda',           '16.789.012/0001-05', 'Juridica', 'eps@epssoft.com.br',           '(31) 3005-5005', '2023-03-14', TRUE),
('Fênix Inovações S.A.',            '17.890.123/0001-06', 'Juridica', 'fenix@fenixinov.com.br',       '(31) 3006-6006', '2023-03-30', TRUE),
('Gama Informática Ltda',           '18.901.234/0001-07', 'Juridica', 'gama@gamainf.com.br',          '(41) 3007-7007', '2023-04-18', TRUE),
('Ômega Solutions EIRELI',          '19.012.345/0001-08', 'Juridica', 'omega@omegasol.com.br',        '(41) 3008-8008', '2023-05-05', TRUE),
('Hélio Desenvolvimento Ltda',      '20.123.456/0001-09', 'Juridica', 'helio@heliodev.com.br',        '(51) 3009-9009', '2023-05-22', TRUE),
('Inova Tecnologia S.A.',           '21.234.567/0001-10', 'Juridica', 'inova@inovatec.com.br',        '(51) 3010-0010', '2023-06-10', TRUE),
('Júpiter Digital Ltda',            '22.345.678/0001-11', 'Juridica', 'jupiter@jupiterdig.com.br',    '(61) 3011-1011', '2023-06-27', TRUE),
('Kronos Sistemas EIRELI',          '23.456.789/0001-12', 'Juridica', 'kronos@kronossys.com.br',      '(61) 3012-2012', '2023-07-14', TRUE),
('Lógica Computação Ltda',          '24.567.890/0001-13', 'Juridica', 'logica@logicacomp.com.br',     '(71) 3013-3013', '2023-08-01', TRUE),
('Matrix Soluções S.A.',            '25.678.901/0001-14', 'Juridica', 'matrix@matrixsol.com.br',      '(71) 3014-4014', '2023-08-18', TRUE),
('Nexus Tecnologia Ltda',           '26.789.012/0001-15', 'Juridica', 'nexus@nexustech.com.br',       '(81) 3015-5015', '2023-09-05', TRUE),
('Orion Networks S.A.',             '27.890.123/0001-16', 'Juridica', 'orion@orionnet.com.br',        '(81) 3016-6016', '2023-09-22', TRUE),
('Pixel Criativo EIRELI',           '28.901.234/0001-17', 'Juridica', 'pixel@pixelcriativo.com.br',   '(85) 3017-7017', '2023-10-10', TRUE),
('Quantum Code Ltda',               '29.012.345/0001-18', 'Juridica', 'quantum@quantumcode.com.br',   '(85) 3018-8018', '2023-10-27', TRUE),
('Radar Softhouse S.A.',            '30.123.456/0001-19', 'Juridica', 'radar@radarsofth.com.br',      '(92) 3019-9019', '2023-11-14', TRUE),
('Sinergia TI Ltda',                '31.234.567/0001-20', 'Juridica', 'sinergia@sinergiati.com.br',   '(92) 3020-0020', '2023-12-01', TRUE),
('Titan Systems EIRELI',            '32.345.678/0001-21', 'Juridica', 'titan@titansys.com.br',        '(11) 3021-1021', '2023-12-18', TRUE),
('Uptime Infraestrutura Ltda',      '33.456.789/0001-22', 'Juridica', 'uptime@uptimeinf.com.br',      '(11) 3022-2022', '2024-01-05', TRUE),
('Vertex Consultoria S.A.',         '34.567.890/0001-23', 'Juridica', 'vertex@vertexcons.com.br',     '(21) 3023-3023', '2024-01-22', TRUE),
('Wave Digital Ltda',               '35.678.901/0001-24', 'Juridica', 'wave@wavedigital.com.br',      '(21) 3024-4024', '2024-02-09', TRUE),
('Xtech Desenvolvimento EIRELI',    '36.789.012/0001-25', 'Juridica', 'xtech@xtechdev.com.br',        '(31) 3025-5025', '2024-02-26', TRUE),
('Yotta Data S.A.',                 '37.890.123/0001-26', 'Juridica', 'yotta@yottadata.com.br',       '(31) 3026-6026', '2024-03-14', TRUE),
('Zion Analytics Ltda',             '38.901.234/0001-27', 'Juridica', 'zion@zionanalytics.com.br',    '(41) 3027-7027', '2024-04-01', TRUE),
('Alpha Cloud S.A.',                '39.012.345/0001-28', 'Juridica', 'alpha@alphacloud.com.br',      '(41) 3028-8028', '2024-04-18', TRUE),
('Bravo Segurança Digital Ltda',    '40.123.456/0001-29', 'Juridica', 'bravo@bravoseg.com.br',        '(51) 3029-9029', '2024-05-05', TRUE),
('Charlie Automação EIRELI',        '41.234.567/0001-30', 'Juridica', 'charlie@charlieaut.com.br',    '(51) 3030-0030', '2024-05-22', TRUE),
('Delta Force TI Ltda',             '42.345.678/0001-31', 'Juridica', 'deltaforce@deltafti.com.br',   '(61) 3031-1031', '2024-06-09', TRUE),
('Echo Sistemas S.A.',              '43.456.789/0001-32', 'Juridica', 'echo@echosys.com.br',          '(61) 3032-2032', '2024-06-26', TRUE),
('Foxtrot Software Ltda',           '44.567.890/0001-33', 'Juridica', 'foxtrot@foxtrotsw.com.br',     '(71) 3033-3033', '2024-07-13', TRUE),
('Golf Tecnologia EIRELI',          '45.678.901/0001-34', 'Juridica', 'golf@golftec.com.br',          '(71) 3034-4034', '2024-07-30', TRUE),
('Hotel Systems S.A.',              '46.789.012/0001-35', 'Juridica', 'hotel@hotelsys.com.br',        '(81) 3035-5035', '2024-08-16', TRUE),
('India Outsourcing Ltda',          '47.890.123/0001-36', 'Juridica', 'india@indiaout.com.br',        '(81) 3036-6036', '2024-09-03', TRUE),
('Juliet Inovação S.A.',            '48.901.234/0001-37', 'Juridica', 'juliet@julietinov.com.br',     '(85) 3037-7037', '2024-09-20', TRUE),
('Kilo Data Ltda',                  '49.012.345/0001-38', 'Juridica', 'kilo@kilodata.com.br',         '(85) 3038-8038', '2024-10-07', TRUE),
('Lima Networks EIRELI',            '50.123.456/0001-39', 'Juridica', 'lima@limanet.com.br',          '(92) 3039-9039', '2024-10-24', TRUE),
('Mike Solutions S.A.',             '51.234.567/0001-40', 'Juridica', 'mike@mikesol.com.br',          '(92) 3040-0040', '2024-11-10', TRUE),
('November Code Ltda',              '52.345.678/0001-41', 'Juridica', 'november@novcode.com.br',      '(11) 3041-1041', '2024-11-27', TRUE),
('Oscar Digital EIRELI',            '53.456.789/0001-42', 'Juridica', 'oscar@oscardig.com.br',        '(11) 3042-2042', '2024-12-14', TRUE),
('Papa Tech S.A.',                  '54.567.890/0001-43', 'Juridica', 'papa@papatech.com.br',         '(21) 3043-3043', '2025-01-01', TRUE),
('Quebec Software Ltda',            '55.678.901/0001-44', 'Juridica', 'quebec@quebecsoft.com.br',     '(21) 3044-4044', '2025-01-18', TRUE),
('Romeo Infraestrutura S.A.',       '56.789.012/0001-45', 'Juridica', 'romeo@romeoinf.com.br',        '(31) 3045-5045', '2025-02-05', TRUE),
-- Pessoa Jurídica inativa
('Sierra Computação Ltda',          '57.890.123/0001-46', 'Juridica', 'sierra@sierracomp.com.br',     '(31) 3046-6046', '2023-06-15', FALSE),
('Tango Soluções EIRELI',           '58.901.234/0001-47', 'Juridica', 'tango@tangosol.com.br',        '(41) 3047-7047', '2023-11-20', FALSE),
('Uniform Systems S.A.',            '59.012.345/0001-48', 'Juridica', 'uniform@uniformsys.com.br',    '(41) 3048-8048', '2024-04-08', FALSE),
('Victor TI Ltda',                  '60.123.456/0001-49', 'Juridica', 'victor@victorti.com.br',       '(51) 3049-9049', '2024-08-22', FALSE),
('Whiskey Analytics S.A.',          '61.234.567/0001-50', 'Juridica', 'whiskey@whiskeyanalytics.com.br','(51) 3050-0050','2025-01-30', FALSE)
ON CONFLICT (documento) DO NOTHING;


-- =====================================================================
-- 4. ORDENS DE SERVIÇO (150 registros)
--    Distribuição: ~40% Concluida, 20% EmAndamento, 20% Aberta, ~10% Cancelada
--    Datas: últimos 12 meses (todas no passado)
-- =====================================================================
DO $$
BEGIN
    IF (SELECT COUNT(*) FROM ordens_servico) < 100 THEN
        INSERT INTO ordens_servico
            (cliente_id, data_abertura, data_conclusao, status, observacao, valor_total, versao)
        SELECT
            c.id,
            (NOW() - ((gs + 5) * INTERVAL '2 days'))::TIMESTAMP,
            CASE
                WHEN gs % 10 BETWEEN 6 AND 9
                THEN (NOW() - ((gs + 5) * INTERVAL '2 days') + INTERVAL '6 days')::TIMESTAMP
                ELSE NULL
            END,
            CASE gs % 10
                WHEN 0 THEN 'Cancelada'
                WHEN 1 THEN 'Cancelada'
                WHEN 2 THEN 'Aberta'
                WHEN 3 THEN 'Aberta'
                WHEN 4 THEN 'EmAndamento'
                WHEN 5 THEN 'EmAndamento'
                ELSE        'Concluida'
            END,
            CASE gs % 6
                WHEN 0 THEN 'Solicitação urgente do cliente'
                WHEN 1 THEN 'Serviço agendado previamente'
                WHEN 2 THEN NULL
                WHEN 3 THEN 'Revisão de entrega anterior'
                WHEN 4 THEN 'Contrato de suporte mensal'
                ELSE        'Manutenção corretiva'
            END,
            0.00,
            1
        FROM generate_series(1, 150) AS gs
        JOIN LATERAL (
            SELECT id FROM clientes WHERE ativo = TRUE
            ORDER BY id
            OFFSET (gs % (SELECT COUNT(*) FROM clientes WHERE ativo = TRUE))
            LIMIT 1
        ) c ON TRUE;
    END IF;
END $$;


-- =====================================================================
-- 5. ITENS DAS ORDENS DE SERVIÇO
--    2 itens por OS com serviços diferentes (offset +7 no ciclo)
-- =====================================================================
DO $$
BEGIN
    IF (SELECT COUNT(*) FROM itens_ordem_servico) < 200 THEN

        -- Item 1: serviço baseado no id da OS
        INSERT INTO itens_ordem_servico
            (ordem_servico_id, servico_id, tipo_item, item_nome,
             quantidade, valor_unitario, percentual_imposto_aplicado, valor_total_item)
        SELECT
            os.id,
            s.id,
            'Servico',
            s.nome,
            1 + (os.id % 3),
            s.valor_base,
            s.percentual_imposto,
            ROUND((1 + (os.id % 3)) * s.valor_base * (1 + s.percentual_imposto / 100.0), 2)
        FROM ordens_servico os
        JOIN LATERAL (
            SELECT id, nome, valor_base, percentual_imposto
            FROM servicos WHERE ativo = TRUE
            ORDER BY id
            OFFSET (os.id % (SELECT COUNT(*) FROM servicos WHERE ativo = TRUE))
            LIMIT 1
        ) s ON TRUE;

        -- Item 2: serviço diferente (offset deslocado por 7)
        INSERT INTO itens_ordem_servico
            (ordem_servico_id, servico_id, tipo_item, item_nome,
             quantidade, valor_unitario, percentual_imposto_aplicado, valor_total_item)
        SELECT
            os.id,
            s.id,
            'Servico',
            s.nome,
            1,
            s.valor_base,
            s.percentual_imposto,
            ROUND(s.valor_base * (1 + s.percentual_imposto / 100.0), 2)
        FROM ordens_servico os
        JOIN LATERAL (
            SELECT id, nome, valor_base, percentual_imposto
            FROM servicos WHERE ativo = TRUE
            ORDER BY id
            OFFSET ((os.id + 7) % (SELECT COUNT(*) FROM servicos WHERE ativo = TRUE))
            LIMIT 1
        ) s ON TRUE;

        -- Item 3: apenas para OS pares (volume extra para performance)
        INSERT INTO itens_ordem_servico
            (ordem_servico_id, servico_id, tipo_item, item_nome,
             quantidade, valor_unitario, percentual_imposto_aplicado, valor_total_item)
        SELECT
            os.id,
            s.id,
            'Servico',
            s.nome,
            2,
            s.valor_base,
            s.percentual_imposto,
            ROUND(2 * s.valor_base * (1 + s.percentual_imposto / 100.0), 2)
        FROM ordens_servico os
        JOIN LATERAL (
            SELECT id, nome, valor_base, percentual_imposto
            FROM servicos WHERE ativo = TRUE
            ORDER BY id
            OFFSET ((os.id + 13) % (SELECT COUNT(*) FROM servicos WHERE ativo = TRUE))
            LIMIT 1
        ) s ON TRUE
        WHERE os.id % 2 = 0;

    END IF;
END $$;


-- =====================================================================
-- 6. RECALCULAR VALOR TOTAL DAS OS
-- =====================================================================
UPDATE ordens_servico os
SET valor_total = (
    SELECT COALESCE(SUM(valor_total_item), 0)
    FROM itens_ordem_servico
    WHERE ordem_servico_id = os.id
)
WHERE valor_total = 0;


-- =====================================================================
-- 7. HISTÓRICO DE STATUS
--    Registra as transições de status de forma coerente com os dados
-- =====================================================================
DO $$
BEGIN
    IF (SELECT COUNT(*) FROM historico_status_os) < 100 THEN

        -- Abertura (todas as OS): status inicial
        INSERT INTO historico_status_os
            (ordem_servico_id, status_anterior, status_novo, data_hora, usuario)
        SELECT
            id,
            NULL,
            'Aberta',
            data_abertura,
            'sistema'
        FROM ordens_servico;

        -- Transição Aberta → EmAndamento (para os que avançaram)
        INSERT INTO historico_status_os
            (ordem_servico_id, status_anterior, status_novo, data_hora, usuario)
        SELECT
            id,
            'Aberta',
            'EmAndamento',
            data_abertura + INTERVAL '1 day',
            'admin'
        FROM ordens_servico
        WHERE status IN ('EmAndamento', 'Concluida', 'Cancelada');

        -- Transição EmAndamento → Concluida
        INSERT INTO historico_status_os
            (ordem_servico_id, status_anterior, status_novo, data_hora, usuario)
        SELECT
            id,
            'EmAndamento',
            'Concluida',
            data_conclusao,
            'admin'
        FROM ordens_servico
        WHERE status = 'Concluida'
          AND data_conclusao IS NOT NULL;

        -- Transição EmAndamento → Cancelada
        INSERT INTO historico_status_os
            (ordem_servico_id, status_anterior, status_novo, data_hora, usuario)
        SELECT
            id,
            'EmAndamento',
            'Cancelada',
            data_abertura + INTERVAL '3 days',
            'admin'
        FROM ordens_servico
        WHERE status = 'Cancelada';

    END IF;
END $$;


-- =====================================================================
-- 8. RESUMO DOS DADOS INSERIDOS
-- =====================================================================
SELECT
    'usuarios'            AS tabela, COUNT(*) AS total FROM usuarios
UNION ALL SELECT 'clientes',           COUNT(*) FROM clientes
UNION ALL SELECT 'servicos',           COUNT(*) FROM servicos
UNION ALL SELECT 'ordens_servico',     COUNT(*) FROM ordens_servico
UNION ALL SELECT 'itens_ordem_servico',COUNT(*) FROM itens_ordem_servico
UNION ALL SELECT 'historico_status_os',COUNT(*) FROM historico_status_os
UNION ALL SELECT 'auditoria',          COUNT(*) FROM auditoria
ORDER BY tabela;
