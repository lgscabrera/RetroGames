-- Etapa 4: dados de exemplo (execute depois do 01)
SET NAMES utf8mb4;

INSERT INTO tb_condicao_jogo (co_condicao_jogo, ds_condicao_jogo) VALUES
(1, 'Novo'), (2, 'Usado'), (3, 'Recondicionado');

INSERT INTO tb_perfil (co_perfil, ds_perfil) VALUES
(1, 'Administrador'), (2, 'Cliente');

INSERT INTO tb_plataforma (co_seq_plataforma, no_plataforma, no_fabricante, nu_ano_lancamento) VALUES
(1, 'Super Nintendo', 'Nintendo', 1990),
(2, 'Mega Drive', 'Sega', 1988),
(3, 'PlayStation', 'Sony', 1994),
(4, 'Nintendo 64', 'Nintendo', 1996),
(5, 'Atari 2600', 'Atari', 1977),
(6, 'Game Boy', 'Nintendo', 1989),
(7, 'Neo Geo', 'SNK', 1990),
(8, 'PC', 'Blizzard Entertainment', 1991);

INSERT INTO tb_genero (co_seq_genero, no_genero) VALUES
(1, 'Plataforma'), (2, 'Ação'), (3, 'RPG'), (4, 'Aventura'),
(5, 'Luta'), (6, 'Corrida'), (7, 'Tiro'), (8, 'Puzzle'),
(9, 'MMORPG'), (10, 'Estratégia'), (11, 'MOBA'), (12, 'Cartas');

INSERT INTO tb_jogo (co_seq_jogo, no_jogo, ds_jogo, nu_ano_lancamento, vl_preco, qt_estoque, st_ativo, dt_cadastro, co_plataforma, co_condicao_jogo) VALUES
(1,  'Super Mario World', 'Clássico de plataforma do Super Nintendo', 1990, 149.90, 3, TRUE,  UTC_TIMESTAMP(), 1, 2),
(2,  'The Legend of Zelda: A Link to the Past', NULL, 1991, 189.90, 2, TRUE,  UTC_TIMESTAMP(), 1, 2),
(3,  'Chrono Trigger', NULL, 1995, 399.90, 1, TRUE,  UTC_TIMESTAMP(), 1, 3),
(4,  'Street Fighter II Turbo', NULL, 1993, 129.90, 4, TRUE,  UTC_TIMESTAMP(), 1, 2),
(5,  'Super Metroid', NULL, 1994, 279.90, 1, TRUE,  UTC_TIMESTAMP(), 1, 2),
(6,  'Sonic the Hedgehog 2', NULL, 1992, 99.90, 5, TRUE,  UTC_TIMESTAMP(), 2, 2),
(7,  'Streets of Rage 2', NULL, 1992, 159.90, 2, TRUE,  UTC_TIMESTAMP(), 2, 2),
(8,  'Phantasy Star IV', NULL, 1993, 249.90, 1, TRUE,  UTC_TIMESTAMP(), 2, 3),
(9,  'Mortal Kombat II', NULL, 1994, 89.90, 0, TRUE,  UTC_TIMESTAMP(), 2, 2),
(10, 'Gran Turismo 2', NULL, 1999, 59.90, 4, TRUE,  UTC_TIMESTAMP(), 3, 2),
(11, 'Final Fantasy VII', NULL, 1997, 199.90, 2, TRUE,  UTC_TIMESTAMP(), 3, 2),
(12, 'Crash Bandicoot', NULL, 1996, 119.90, 3, TRUE,  UTC_TIMESTAMP(), 3, 1),
(13, 'Metal Gear Solid', NULL, 1998, 129.90, 1, TRUE,  UTC_TIMESTAMP(), 3, 2),
(14, 'Super Mario 64', NULL, 1996, 249.90, 2, TRUE,  UTC_TIMESTAMP(), 4, 2),
(15, 'GoldenEye 007', NULL, 1997, 229.90, 3, TRUE,  UTC_TIMESTAMP(), 4, 2),
(16, 'Mario Kart 64', NULL, 1996, 199.90, 4, TRUE,  UTC_TIMESTAMP(), 4, 2),
(17, 'Pitfall!', NULL, 1982, 79.90, 2, TRUE,  UTC_TIMESTAMP(), 5, 2),
(18, 'Tetris', NULL, 1989, 89.90, 5, TRUE,  UTC_TIMESTAMP(), 6, 2),
(19, 'Pokémon Red', NULL, 1998, 179.90, 2, TRUE,  UTC_TIMESTAMP(), 6, 2),
(20, 'Kirby''s Dream Land', NULL, 1992, 99.90, 1, FALSE, UTC_TIMESTAMP(), 6, 3),
(21, 'World of Warcraft: Midnight', 'Atual expansão de World of Warcraft, na saga Worldsoul.', 2026, 149.90, 10, TRUE, UTC_TIMESTAMP(), 8, 1),
(22, 'Warcraft: Orcs & Humans', 'RTS original da Blizzard.', 1994, 79.90, 5, TRUE, UTC_TIMESTAMP(), 8, 1),
(23, 'Warcraft II: Tides of Darkness', 'Segundo jogo da série Warcraft.', 1995, 89.90, 5, TRUE, UTC_TIMESTAMP(), 8, 1),
(24, 'Warcraft III: Reign of Chaos', 'RTS com campanha de Azeroth e heróis.', 2002, 119.90, 6, TRUE, UTC_TIMESTAMP(), 8, 1),
(25, 'Warcraft III: The Frozen Throne', 'Expansão de Warcraft III.', 2003, 99.90, 6, TRUE, UTC_TIMESTAMP(), 8, 1),
(26, 'Diablo', 'Action RPG original de Tristram.', 1996, 89.90, 5, TRUE, UTC_TIMESTAMP(), 8, 1),
(27, 'Diablo II', 'Aventura de ação em quatro atos sombrios.', 2000, 109.90, 5, TRUE, UTC_TIMESTAMP(), 8, 1),
(28, 'Diablo II: Lord of Destruction', 'Expansão de Diablo II.', 2001, 99.90, 5, TRUE, UTC_TIMESTAMP(), 8, 1),
(29, 'Diablo III', 'Action RPG de luta contra demônios e Lúcifer.', 2012, 129.90, 8, TRUE, UTC_TIMESTAMP(), 8, 1),
(30, 'Diablo III: Reaper of Souls', 'Expansão com a campanha da Morte.', 2014, 79.90, 6, TRUE, UTC_TIMESTAMP(), 8, 1),
(31, 'Diablo IV', 'Quarta aventura principal de Diablo.', 2023, 249.90, 8, TRUE, UTC_TIMESTAMP(), 8, 1),
(32, 'StarCraft', 'Estratégia em tempo real com três povos.', 1998, 99.90, 6, TRUE, UTC_TIMESTAMP(), 8, 1),
(33, 'StarCraft: Brood War', 'Expansão oficial de StarCraft.', 1998, 89.90, 5, TRUE, UTC_TIMESTAMP(), 8, 1),
(34, 'StarCraft II: Wings of Liberty', 'Primeira campanha de StarCraft II.', 2010, 119.90, 6, TRUE, UTC_TIMESTAMP(), 8, 1),
(35, 'StarCraft II: Heart of the Swarm', 'Campanha de Kerrigan em StarCraft II.', 2013, 99.90, 5, TRUE, UTC_TIMESTAMP(), 8, 1),
(36, 'StarCraft II: Legacy of the Void', 'Campanha dos Protoss em StarCraft II.', 2015, 99.90, 5, TRUE, UTC_TIMESTAMP(), 8, 1),
(37, 'Overwatch', 'Hero shooter da Blizzard.', 2016, 149.90, 8, TRUE, UTC_TIMESTAMP(), 8, 1),
(38, 'Overwatch 2', 'Versão atualizada do hero shooter.', 2022, 99.90, 10, TRUE, UTC_TIMESTAMP(), 8, 1),
(39, 'Hearthstone', 'Jogo digital de cartas da Blizzard.', 2014, 59.90, 10, TRUE, UTC_TIMESTAMP(), 8, 1),
(40, 'Heroes of the Storm', 'MOBA com personagens das franquias Blizzard.', 2015, 69.90, 7, TRUE, UTC_TIMESTAMP(), 8, 1),
(41, 'The Lost Vikings', 'Puzzle-platformer original da Blizzard.', 1992, 49.90, 3, TRUE, UTC_TIMESTAMP(), 8, 1);

INSERT INTO tb_jogo_genero (co_jogo, co_genero) VALUES
(1,1),(1,4),(2,4),(2,2),(3,3),(3,4),(4,5),(5,2),(5,4),(6,1),
(6,2),(7,2),(8,3),(9,5),(10,6),(11,3),(11,4),(12,1),(13,2),(13,4),
(14,1),(14,4),(15,7),(15,2),(16,6),(17,1),(18,8),(19,3),(19,4),(20,1),
(21,3),(21,4),(21,9),
(22,10),(23,10),(24,10),(25,10),
(26,2),(26,3),(26,4),(27,2),(27,3),(27,4),(28,2),(28,3),(28,4),
(29,2),(29,3),(29,4),(30,2),(30,3),(30,4),(31,2),(31,3),(31,4),
(32,10),(33,10),(34,10),(35,10),(36,10),
(37,2),(37,7),(38,2),(38,7),
(39,12),(40,11),(41,1),(41,4),(41,8);
