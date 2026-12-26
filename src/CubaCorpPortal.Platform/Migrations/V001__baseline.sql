-- V001__baseline.sql - PostgreSQL 18 (NFR-004). One transaction. Re-runnable.
-- The four stored records of the Cuba Corp Portal (Design Model, Persistent Data Classes).
BEGIN;

CREATE TABLE IF NOT EXISTS clocking_record (
  clocking_id      uuid        NOT NULL,
  append_seq       bigint      GENERATED ALWAYS AS IDENTITY,
  ad_user_id       text        NOT NULL,
  work_date        date        NOT NULL,
  press_id         uuid        NULL,
  clock_in_utc     timestamptz NOT NULL,
  clock_out_utc    timestamptz NULL,
  source           text        NOT NULL,
  recorded_by      text        NOT NULL,
  recorded_at_utc  timestamptz NOT NULL,
  previous_value   text        NULL,
  reason           text        NULL,
  CONSTRAINT pk_clocking_record PRIMARY KEY (clocking_id),
  CONSTRAINT ck_clocking_source CHECK (source IN ('Employee','HrCorrection','HrInsertion')),
  CONSTRAINT ck_clocking_press_key CHECK (source <> 'Employee' OR press_id IS NOT NULL),
  CONSTRAINT ck_clocking_hr_reason CHECK (source = 'Employee' OR (reason IS NOT NULL AND btrim(reason) <> '')),
  CONSTRAINT ck_clocking_reason_not_blank CHECK (reason IS NULL OR btrim(reason) <> ''),
  CONSTRAINT ck_clocking_pair_order CHECK (clock_out_utc IS NULL OR clock_out_utc > clock_in_utc),
  CONSTRAINT ck_clocking_previous_value CHECK (previous_value IS NULL OR source <> 'Employee')
) WITH (fillfactor = 100);

CREATE UNIQUE INDEX IF NOT EXISTS ux_clocking_press
  ON clocking_record (ad_user_id, work_date, press_id) WHERE press_id IS NOT NULL;
CREATE UNIQUE INDEX IF NOT EXISTS ux_clocking_day_open
  ON clocking_record (ad_user_id, work_date)
  WHERE source = 'Employee' AND clock_out_utc IS NULL;
CREATE UNIQUE INDEX IF NOT EXISTS ux_clocking_day_complete
  ON clocking_record (ad_user_id, work_date)
  WHERE source = 'Employee' AND clock_out_utc IS NOT NULL;
CREATE INDEX IF NOT EXISTS ix_clocking_day
  ON clocking_record (ad_user_id, work_date, append_seq DESC);
CREATE INDEX IF NOT EXISTS ix_clocking_month
  ON clocking_record (work_date, ad_user_id, append_seq DESC)
  INCLUDE (clock_in_utc, clock_out_utc, source);

CREATE TABLE IF NOT EXISTS audit_record (
  audit_id          uuid        NOT NULL,
  audited_type      text        NOT NULL,
  audited_id        text        NOT NULL,
  action            text        NOT NULL,
  actor_ad_user_id  text        NOT NULL,
  occurred_at_utc   timestamptz NOT NULL,
  previous_value    text        NULL,
  reason            text        NULL,
  CONSTRAINT pk_audit_record PRIMARY KEY (audit_id),
  CONSTRAINT ck_audit_type CHECK (audited_type IN ('News','Clocking','Category')),
  CONSTRAINT ck_audit_action CHECK (
    (audited_type = 'News'     AND action IN ('Publish','Edit','Unpublish','Feature')) OR
    (audited_type = 'Clocking' AND action IN ('Correct','Insert')) OR
    (audited_type = 'Category' AND action IN ('CategorySet','CategoryCleared'))),
  CONSTRAINT ck_audit_previous_value CHECK (previous_value IS NULL OR audited_type = 'Clocking'),
  CONSTRAINT ck_audit_reason CHECK (reason IS NULL OR audited_type = 'Clocking'),
  CONSTRAINT ck_audit_reason_not_blank CHECK (reason IS NULL OR btrim(reason) <> ''),
  CONSTRAINT ck_audit_clocking_reason CHECK (audited_type <> 'Clocking' OR (reason IS NOT NULL AND btrim(reason) <> ''))
) WITH (fillfactor = 100);

CREATE INDEX IF NOT EXISTS ix_audit_subject
  ON audit_record (audited_type, audited_id, occurred_at_utc);
CREATE INDEX IF NOT EXISTS ix_audit_occurred
  ON audit_record (occurred_at_utc);

CREATE TABLE IF NOT EXISTS news_item (
  news_item_id      uuid        NOT NULL,
  title             text        NOT NULL,
  body              text        NOT NULL,
  published_on      date        NOT NULL,
  category          text        NOT NULL,
  state             text        NOT NULL DEFAULT 'Published',
  is_featured       boolean     NOT NULL DEFAULT false,
  author_ad_user_id text        NOT NULL,
  published_at_utc  timestamptz NOT NULL,
  CONSTRAINT pk_news_item PRIMARY KEY (news_item_id),
  CONSTRAINT ck_news_category CHECK (category IN ('General','HR','IT','Events')),
  CONSTRAINT ck_news_state CHECK (state IN ('Published','Unpublished')),
  CONSTRAINT ck_news_title CHECK (btrim(title) <> ''),
  CONSTRAINT ck_news_body CHECK (btrim(body) <> ''),
  CONSTRAINT ck_news_featured_published CHECK (is_featured = false OR state = 'Published')
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_news_featured
  ON news_item (is_featured) WHERE is_featured = true;
CREATE INDEX IF NOT EXISTS ix_news_feed
  ON news_item (published_on DESC, published_at_utc DESC) WHERE state = 'Published';
CREATE INDEX IF NOT EXISTS ix_news_category_feed
  ON news_item (category, published_on DESC) WHERE state = 'Published';

CREATE TABLE IF NOT EXISTS worker_category_link (
  ad_user_id text NOT NULL,
  category   text NOT NULL,
  CONSTRAINT pk_worker_category_link PRIMARY KEY (ad_user_id),
  CONSTRAINT ck_worker_category CHECK (category IN ('Full-time','Part-time','Contractor','Intern'))
);

COMMIT;
