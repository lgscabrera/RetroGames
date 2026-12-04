-- Corrige nomes de gêneros que já foram gravados com caracteres substitutos.
SET NAMES utf8mb4;

UPDATE tb_genero
SET no_genero = 'Ação'
WHERE no_genero = 'A????o';

UPDATE tb_genero
SET no_genero = 'Estratégia'
WHERE no_genero = 'Estrat??gia';
