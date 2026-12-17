DROP FUNCTION IF EXISTS developer_select, developer_insert, developer_update, developer_delete;
DROP TABLE IF EXISTS developer, proyek CASCADE;

CREATE TABLE proyek (
    id_proyek   SERIAL PRIMARY KEY,
    nama_proyek VARCHAR(100) NOT NULL,
    client      VARCHAR(100) NOT NULL,
    budget      BIGINT NOT NULL
);

CREATE TABLE developer (
    id_dev   SERIAL PRIMARY KEY,
    nama_dev VARCHAR(100) NOT NULL,
    status_kontrak VARCHAR(20) NOT NULL CHECK (status_kontrak IN ('Fulltime', 'Freelance')),
    fitur_selesai  INT NOT NULL CHECK (fitur_selesai >= 0),
    jumlah_bug     INT NOT NULL CHECK (jumlah_bug >= 0),
    id_proyek      INT NOT NULL REFERENCES proyek (id_proyek)
);

INSERT INTO proyek (nama_proyek, client, budget) VALUES
('Web Company Profile', 'CV Sejahtera', 8000000),
('Sistem Parkir QR', 'Dinas Perhubungan', 15000000),
('IoT Agriculture App', 'Tani Maju Indonesia', 25000000),
('E-Commerce Startup', 'PT Maju Mundur', 100000000),
('AI Fraud Detection', 'Unicorn Fintech', 150000000);

INSERT INTO developer (nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek) VALUES
('Andi', 'Fulltime', 5, 2, 1),
('Dewi', 'Freelance', 3, 0, 1),
('Budi', 'Fulltime', 4, 1, 2),
('Citra', 'Fulltime', 6, 3, 2),
('Eka', 'Fulltime', 8, 4, 3),
('Fajar', 'Fulltime', 7, 2, 3),
('Gina', 'Fulltime', 10, 5, 4),
('Hadi', 'Freelance', 4, 1, 4),
('Intan', 'Fulltime', 12, 6, 5),
('Joko', 'Fulltime', 11, 3, 5);

CREATE OR REPLACE FUNCTION developer_select()
RETURNS TABLE (_id INT, _nama VARCHAR, _status VARCHAR, _fitur INT, _bug INT, _id_proyek INT, _nama_proyek VARCHAR)
LANGUAGE sql AS $$
    SELECT d.id_dev, d.nama_dev, d.status_kontrak, d.fitur_selesai, d.jumlah_bug,
           p.id_proyek, p.nama_proyek
    FROM developer d
    JOIN proyek p ON p.id_proyek = d.id_proyek
    ORDER BY d.id_dev;
$$;

CREATE OR REPLACE FUNCTION developer_insert(_nama TEXT, _status TEXT, _fitur INT, _bug INT, _id_proyek INT)
RETURNS INT
LANGUAGE sql AS $$
    INSERT INTO developer (nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek)
    VALUES (_nama, _status, _fitur, _bug, _id_proyek)
    RETURNING id_dev;
$$;

CREATE OR REPLACE FUNCTION developer_update(_id INT, _nama TEXT, _status TEXT, _fitur INT, _bug INT, _id_proyek INT)
RETURNS VOID
LANGUAGE sql AS $$
    UPDATE developer
    SET nama_dev = _nama, status_kontrak = _status, fitur_selesai = _fitur,
        jumlah_bug = _bug, id_proyek = _id_proyek
    WHERE id_dev = _id;
$$;

CREATE OR REPLACE FUNCTION developer_delete(_id INT)
RETURNS VOID
LANGUAGE sql AS $$
    DELETE FROM developer WHERE id_dev = _id;
$$;
