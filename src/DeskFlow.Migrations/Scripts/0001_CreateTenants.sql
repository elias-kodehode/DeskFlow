
-- pk_ = PRIMARY KEY
-- fk_ = FOREIGN KEY
-- uq_ = UNIQUE CONSTRAINT
-- ck_ = CHECK CONSTRAINT
-- ix_ = INDEX
CREATE TABLE tenants(
	id			UUID			NOT NULL,
	name		VARCHAR(100)	NOT NULL,
	subdomain	VARCHAR(63)		NOT NULL,
	is_active	BOOLEAN NOT		NULL,
	created_at	TIMESTAMPTZ		NOT NULL,

	CONSTRAINT pk_tenants
		PRIMARY KEY (id),
	
	CONSTRAINT uq_tenants_subdomain
		UNIQUE(subdomain),

	CONSTRAINT ck_tenants_name_length
		CHECK (CHAR_LENGTH(name) >= 2),

	CONSTRAINT ck_tenants_subdomain_length
		CHECK(CHAR_LENGTH(subdomain) >= 3),

	CONSTRAINT ck_tenants_subdomain_lowercase
		CHECK(subdomain = LOWER(subdomain))
);