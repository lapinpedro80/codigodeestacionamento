CREATE DATABASE estacionamento;
USE estacionamento;
CREATE TABLE vagas (
id INT AUTO_INCREMENT PRIMARY KEY,
  numero_vaga INT NOT NULL,
  status BOOLEAN NOT NULL DEFAULT FALSE -- FALSE para vaga livre, TRUE para vaga ocupada
);



CREATE TABLE veiculos (
  id INT AUTO_INCREMENT PRIMARY KEY,
  modelo VARCHAR(50),
  placa VARCHAR(10) NOT NULL,
  cor VARCHAR(20),
  data_entrada DATETIME,
  vaga_id INT,
  FOREIGN KEY (vaga_id) REFERENCES vagas(id)
);