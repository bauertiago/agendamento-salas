CREATE TABLE sala (
	id SERIAL PRIMARY KEY,
	nome VARCHAR(100) NOT NULL UNIQUE,
	CONSTRAINT chk_nome_nao_vazio CHECK (TRIM(nome) <> '')
); 

CREATE TABLE agendamento (
	id SERIAL PRIMARY KEY,
	sala_id INT NOT NULL,
	data_inicio TIMESTAMP NOT NULL,
	data_fim TIMESTAMP NOT NULL,
	CONSTRAINT fk_agendamento_sala FOREIGN KEY (sala_id) REFERENCES sala(id),
	CONSTRAINT chk_data_valida CHECK (data_fim > data_inicio)
); 

CREATE TABLE log_operacao ( 
	id SERIAL PRIMARY KEY, 
	nome_tabela VARCHAR(50) NOT NULL, 
	operacao VARCHAR(10) NOT NULL, 
	data_hora TIMESTAMP DEFAULT CURRENT_TIMESTAMP
); 

CREATE OR REPLACE FUNCTION log_func() 
RETURNS TRIGGER AS $$
BEGIN 
	INSERT INTO log_operacao (nome_tabela, operacao) 
	VALUES (TG_TABLE_NAME, TG_OP); 
	RETURN NEW;
END; 
$$ LANGUAGE plpgsql; 

CREATE TRIGGER log_sala
AFTER INSERT OR UPDATE OR DELETE ON sala 
FOR EACH ROW EXECUTE FUNCTION log_func(); 

CREATE TRIGGER log_agendamento 
AFTER INSERT OR UPDATE OR DELETE ON agendamento 
FOR EACH ROW EXECUTE FUNCTION log_func(); 

CREATE OR REPLACE FUNCTION conflito_agendamento() 
RETURNS TRIGGER AS $$ 
BEGIN 
	IF EXISTS ( 
		SELECT 1 FROM agendamento 
		WHERE sala_id = NEW.sala_id 
		AND ( 
			NEW.data_inicio < data_fim AND NEW.data_fim > data_inicio 
		) 
	) THEN 
		RAISE EXCEPTION 'Conflito de horário!';
	END IF;
	RETURN NEW;
END; 
$$ LANGUAGE plpgsql; 

CREATE TRIGGER trg_conflito 
BEFORE INSERT OR UPDATE ON agendamento 
FOR EACH ROW EXECUTE FUNCTION conflito_agendamento(); 

CREATE OR REPLACE FUNCTION bloquear_delete() 
RETURNS TRIGGER AS $$ 
BEGIN 
	IF EXISTS ( 
		SELECT 1 FROM agendamento 
		WHERE sala_id = OLD.id AND data_inicio > NOW()
	) THEN 
		RAISE EXCEPTION 'A sala possui agendamento futuro!'; 
	END IF; 
	RETURN OLD; 
END; 
$$ LANGUAGE plpgsql; 

CREATE TRIGGER trg_delete_sala 
BEFORE DELETE ON sala 
FOR EACH ROW EXECUTE FUNCTION bloquear_delete();