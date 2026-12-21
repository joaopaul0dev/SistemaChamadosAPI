
-- 1. Listagem geral de chamados 
SELECT Id, Titulo, Status, Prioridade
FROM Chamados
ORDER BY Id DESC;

-- 2. Total de chamados por Status 
SELECT Status, COUNT(*) AS TotalChamados
FROM Chamados
GROUP BY Status
ORDER BY TotalChamados DESC;

-- 3. Total de chamados por Prioridade
SELECT Prioridade, COUNT(*) AS TotalChamados
FROM Chamados
GROUP BY Prioridade
ORDER BY TotalChamados DESC;

-- 4. Chamados urgentes/alta prioridade que ainda não foram resolvidos
SELECT Id, Titulo, Descricao, Status, Prioridade
FROM Chamados
WHERE Prioridade = 'Alta'
  AND Status <> 'Resolvido'
ORDER BY Id ASC;

-- 5. Busca por palavra-chave título ou descrição
SELECT Id, Titulo, Status, Prioridade
FROM Chamados
WHERE Titulo LIKE '%erro%'
   OR Descricao LIKE '%erro%';
