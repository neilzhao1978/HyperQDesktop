--
-- PostgreSQL database dump
--

\restrict NtADPhDQLRccx9z9qUqMlef6T8WHIqGYNHJxv8AG6kG2fufyeOGEaXALwd1SoFL

-- Dumped from database version 9.2.4
-- Dumped by pg_dump version 18.6

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: public; Type: SCHEMA; Schema: -; Owner: postgres
--

-- *not* creating schema, since initdb creates it


ALTER SCHEMA public OWNER TO postgres;

--
-- Name: sp_upgrade(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.sp_upgrade() RETURNS character varying
    LANGUAGE plpgsql
    AS $$
declare count11 varchar(2);
declare code varchar(2);
declare isexist integer;
begin
    select count(*) into count11 from VERSION_INFO where version='1.25';
    if count11 = '0' then
        select count(*) into count11 from VERSION_INFO where version='1.24';
        if count11 = '0' then
            select count(*) into count11 from VERSION_INFO where version='1.23';
            if count11 = '0' then
                select count(*) into count11 from VERSION_INFO where version='1.22';
                if count11 = '0' then
                    select count(*) into count11 from VERSION_INFO where version='1.21';
                    if count11 = '0' then
                        --升级数据库脚本，由1.0升级到1.1版本部分
                        select count(*) into isexist from information_schema.columns where (table_name = 'users' or table_name = 'users') and (column_name='usercertid' or column_name='USERCERTID');
                        if isexist=0 then
                            ALTER TABLE USERS ADD USERCERTID varchar(500) NULL;
                        end if;
                        select count(*) into isexist from information_schema.columns where (table_name = 'exam_master' or table_name = 'EXAM_MASTER') and (column_name='ca_signature' or column_name='CA_SIGNATURE');
                        if isexist=0 then
                            ALTER TABLE exam_master ADD ca_signature varchar(6000) NULL;
                        end if;
                        select count(*) into isexist from information_schema.columns where (table_name = 'exam_diagnosis_history' or table_name = 'exam_diagnosis_history') and (column_name='ca_signature' or column_name='CA_SIGNATURE');
                        if isexist=0 then
                            ALTER TABLE exam_diagnosis_history ADD ca_signature varchar(6000) NULL;
                        end if;
                        select count(*) into isexist from information_schema.columns where (table_name = 'exam_diagnosis_history' or table_name = 'exam_diagnosis_history') and (column_name='electronic_stamp' or column_name='ELECTRONIC_STAMP');
                        if isexist=0 then
                            ALTER TABLE exam_diagnosis_history ADD electronic_stamp bytea;
                        end if;
                        select count(*) into isexist from information_schema.columns where (table_name = 'exam_master' or table_name = 'EXAM_MASTER') and (column_name='electronic_stamp' or column_name='ELECTRONIC_STAMP');
                        if isexist=0 then
                            ALTER TABLE exam_master ADD electronic_stamp bytea;
                        end if;
                        select count(*) into isexist from information_schema.columns where (table_name = 'users' or table_name = 'users') and (column_name='datetime_stamp' or column_name='DATETIME_STAMP');
                        if isexist=0 then
                            ALTER TABLE USERS ADD DATETIME_STAMP varchar(2000) NULL;
                        end if;
                        select count(*) into isexist from information_schema.columns where (table_name = 'EXAM_MASTER' or table_name = 'exam_master') and (column_name='usercertid' or column_name='USERCERTID');
                        if isexist=0 then
                            ALTER TABLE EXAM_MASTER ADD USERCERTID VARCHAR(500) NULL;
                        end if;
                        select count(*) into isexist from information_schema.columns where (table_name = 'EXAM_MASTER' or table_name = 'exam_master') and (column_name='datetime_stamp' or column_name='DATETIME_STAMP');
                        if isexist=0 then
                            ALTER TABLE EXAM_MASTER ADD DATETIME_STAMP VARCHAR(2000) NULL;
                        end if;
                        select count(*) into isexist from information_schema.columns where (table_name = 'EXAM_DIAGNOSIS_HISTORY' or table_name = 'exam_diagnosis_history') and (column_name='usercertid' or column_name='USERCERTID');
                        if isexist=0 then
                            ALTER TABLE EXAM_DIAGNOSIS_HISTORY ADD USERCERTID VARCHAR(500) NULL;
                        end if;
                        select count(*) into isexist from information_schema.columns where (table_name = 'EXAM_DIAGNOSIS_HISTORY' or table_name = 'exam_diagnosis_history') and (column_name='datetime_stamp' or column_name='DATETIME_STAMP');
                        if isexist=0 then
                            ALTER TABLE EXAM_DIAGNOSIS_HISTORY ADD DATETIME_STAMP VARCHAR(2000) NULL;
                        end if;
                        select exam_class_code into code from exam_class_dict where exam_class_code='3';
                        if code is null then
                            insert into exam_class_dict (SERIAL_NO, EXAM_CLASS_CODE, EXAM_CLASS_NAME, IS_VALID, ITEM_STATUS) VALUES (3, '3', 'Holter ECG', '1', 1);
                        end if;
                        select exam_item_code into code from exam_item_dict where exam_item_code='4';
                        if code is null then
                            insert into exam_item_dict (SERIAL_NO, exam_item_code,exam_item_name,is_valid,item_status,currency_unit) values(7,'4','HRV','1','1','USD');    
                            insert into exam_class_item_dict values('1','4');
                        end if;
                        select exam_item_code into code from exam_item_dict where exam_item_code='5';
                        if code is null then
                            insert into exam_item_dict (SERIAL_NO, exam_item_code,exam_item_name,is_valid,item_status,currency_unit) values(8,'5','VCG','1','1','USD');
                            insert into exam_class_item_dict values('1','5');
                        end if;
                        select exam_item_code into code from exam_item_dict where exam_item_code='11';
                        if code is null then
                            INSERT INTO EXAM_ITEM_DICT (SERIAL_NO, EXAM_ITEM_CODE, EXAM_ITEM_NAME, IS_VALID, ITEM_STATUS, CURRENCY_UNIT) VALUES (5, '11', '18-lead Resting ECG', '1', 1, 'USD');
                            INSERT INTO EXAM_CLASS_ITEM_DICT (EXAM_CLASS_CODE, EXAM_ITEM_CODE) VALUES ('1', '11');
                        end if;
                        select exam_item_code into code from exam_item_dict where exam_item_code='12';
                        if code is null then
                            INSERT INTO EXAM_ITEM_DICT (SERIAL_NO, EXAM_ITEM_CODE, EXAM_ITEM_NAME, IS_VALID, ITEM_STATUS, CURRENCY_UNIT) VALUES (11, '12', '3-lead Holter ECG', '1', 1, 'USD');
                            INSERT INTO EXAM_CLASS_ITEM_DICT (EXAM_CLASS_CODE, EXAM_ITEM_CODE) VALUES ('3', '12');
                        end if;
                        select exam_item_code into code from exam_item_dict where exam_item_code='13';
                        if code is null then
                            INSERT INTO EXAM_ITEM_DICT (SERIAL_NO, EXAM_ITEM_CODE, EXAM_ITEM_NAME, IS_VALID, ITEM_STATUS, CURRENCY_UNIT) VALUES (12, '13', '12-lead Holter ECG', '1', 1, 'USD');
                            INSERT INTO EXAM_CLASS_ITEM_DICT (EXAM_CLASS_CODE, EXAM_ITEM_CODE) VALUES ('3', '13');
                        end if;
                        --///////////    
                        --//////////升级数据库脚本，由1.1升级到1.2版本部分
                        --删除多余的视图
                        drop view  if exists view_patinfo_exammaster_exam;
                        drop view  if exists view_examed;
                        drop view  if exists view_registed_exam;
                        drop view  if exists view_requested_exam;
                        drop view  if exists view_allexamlist;
                        alter table exam_master alter column body_height type varchar(10) ;
                        alter table exam_master alter column body_weight type varchar(10) ;
                        alter table exam_master alter column systolic_pressure type varchar(10) ;
                        alter table exam_master alter column diastolic_pressure type varchar(10) ;
                        --查询列表视图
                        CREATE OR REPLACE VIEW view_allexamlist AS 
                        SELECT exam_master.heart_rate, exam_master.p_duration, exam_master.pr_interval, 
                        exam_master.qrs_duration, exam_master.qt_interval, exam_master.qtc_interval, 
                        exam_master.p_axis, exam_master.qrs_axis, exam_master.t_axis, 
                        exam_master.regist_date_time, exam_master.req_date_time, 
                        exam_master.order_date_time, exam_master.age, 
                        exam_master.change_status AS change_status_name, exam_master.exam_item, 
                        exam_master.performed_by, exam_master.result_status, 
                        exam_disable_history.disable_date_time, 
                        exam_disable_history.user_id AS disable_user_name, 
                        exam_disable_history.reason, exam_master.fee, 
                        exam_master.currency_unit AS currency_unit_name, exam_master.doctor_advice, 
                        exam_master.priority, exam_master.priority AS priority_name, 
                        exam_master.exam_date_time, exam_master.diag_result, 
                        req_dept_dict.dept_name AS req_dept_name, exam_master.sickbed_no, 
                        exam_master.visit_id, exam_master.patient_source AS patient_source_name, 
                        exam_master.exam_id, exam_master.appoint_id, 
                        exam_master.result_status AS exam_result_status_name, 
                        exam_master.filedelivery_status AS filedelivery_name, 
                        exam_master.upload_status AS upload_name, 
                        exam_master.export_status AS export_name, 
                        exam_master.print_status AS print_name, 
                        exam_master.exam_class AS exam_class_name, 
                        exam_master.exam_item AS exam_item_name, 
                        exam_master.performed_by AS dept_name, exam_master.device_id AS device_name, 
                        user2.user_name AS technician_name, p.patient_id, p.patient_name, 
                        exam_master.req_physician, p.sex AS sex_name, 
                        exam_master.age_unit AS age_unit_name, 
                        user1.user_name AS reporter_name, exam_master.report_date_time, 
                        exam_master.severity AS severity_name, exam_master.record_guid, 
                        exam_master.custom_1, exam_master.custom_2, p.date_of_birth, 
                        race_dict.race_flag AS race_name, exam_master.consultation_purpose
                        FROM exam_master
                        left join users user2 on user2.user_id=exam_master.technician
                        left join users user1 on user1.user_id=exam_master.reporter
                        LEFT JOIN req_dept_dict ON req_dept_dict.dept_code  =  req_dept 
                        LEFT JOIN exam_disable_history ON  exam_master.exam_id  = exam_disable_history.exam_id , 
                        patient_info p
                        LEFT JOIN sex_dict ON sex_dict.sex_flag  = p.sex 
                        LEFT JOIN race_dict ON race_dict.race_flag  = p.race 
                        WHERE p.patient_id  =  exam_master.patient_id ;
                        --获取用户权限视图
                        CREATE OR REPLACE VIEW view_user_right AS 
                        SELECT role_of_user.user_id, right_of_role.right_id, right_of_role.dept_code, 
                        right_detail.right_name
                        FROM right_of_role
                        JOIN role_class ON right_of_role.role_class_id = role_class.class_id
                        JOIN right_detail ON right_of_role.right_id = right_detail.right_id
                        JOIN role_of_user ON role_class.class_id = role_of_user.class_id
                        WHERE (right_of_role.role_class_id IN ( SELECT role_of_user_nickname.class_id
                        FROM role_of_user role_of_user_nickname
                        WHERE role_class.is_valid = 1));
    
                        update CURRENCY_UNIT_DICT set is_default='0' where unit_code='USD';
                        select count(*) into count11 from VERSION_INFO where version<'1.21';
    
                        delete from ROLE_OF_USER;
                        delete from RIGHT_OF_ROLE;
                        delete from ROLE_CLASS ;
                        INSERT INTO ROLE_CLASS (CLASS_ID, CLASS_NAME, IS_VALID, DESCRIPTION) VALUES (1, 'Exam.', 1, '');
                        INSERT INTO ROLE_CLASS (CLASS_ID, CLASS_NAME, IS_VALID, DESCRIPTION) VALUES (2, 'Diagnose', 1, '');
                        INSERT INTO ROLE_CLASS (CLASS_ID, CLASS_NAME, IS_VALID, DESCRIPTION) VALUES (3, 'Print', 1, '');
                        INSERT INTO ROLE_CLASS (CLASS_ID, CLASS_NAME, IS_VALID, DESCRIPTION) VALUES (4, 'System Setting', 1, '');
                        INSERT INTO ROLE_CLASS (CLASS_ID, CLASS_NAME, IS_VALID, DESCRIPTION) VALUES (5, 'Hospital Administrator', 1, '');
    
                        INSERT INTO ROLE_OF_USER (USER_ID, CLASS_ID) VALUES ('ECG', 1);
                        INSERT INTO ROLE_OF_USER (USER_ID, CLASS_ID) VALUES ('ECG', 2);
                        INSERT INTO ROLE_OF_USER (USER_ID, CLASS_ID) VALUES ('ECG', 3);
                        INSERT INTO ROLE_OF_USER (USER_ID, CLASS_ID) VALUES ('ECG', 4);
                        INSERT INTO ROLE_OF_USER (USER_ID, CLASS_ID) VALUES ('ECG', 5);
                        --1.21开始增加了权限，因此不能删除表RIGHT_OF_ROLE里的内容
                        --检查医生权限点
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (1, 1, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (1, 8, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (1, 2, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (1, 5, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (1, 6, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (1, 12, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (1, 14, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (1, 4, 1);
                        --诊断医生权限点
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (2, 7, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (2, 8, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (2, 2, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (2, 33, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (2, 14, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (2, 32, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (2, 18, 1);
                        --打印
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (3, 9, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (3, 14, 1);
                        --系统设置
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (4, 24, 1);
                        --管理员权限点
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (5, 12, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (5,14, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (5, 31, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (5, 10, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (5, 21, 1);
                        INSERT INTO RIGHT_OF_ROLE (ROLE_CLASS_ID, RIGHT_ID, DEPT_CODE) VALUES (5, 22, 1);
              
                        --//升级数据库脚本，由1.2升级到1.21版本部分
                        drop view  if exists view_allexamlist;
                        alter table exam_record_collection alter column race  type varchar(20) ;
                        alter table DEPT_DICT    alter column PHONE_NUMBER  type varchar(30) ;
                        alter table EXAM_APPOINTS alter column PHONE_NUMBER  type varchar(30) ;
                        alter table exam_record_collection alter column phone_number  type varchar(30) ;
                        alter table ECG_DEVICES_DICT alter column DEVICE_MODLE  type varchar(30) ;
                        select count(*) into isexist from information_schema.columns where (table_name = 'EXAM_MASTER ' or table_name = 'exam_master') and (column_name='chk_date_time' or column_name='CHK_DATE_TIME');
                        if isexist=0 then
                            ALTER TABLE EXAM_MASTER ADD CHK_DATE_TIME timestamp NULL;
                        end if;
                
                        select count(*) into isexist from information_schema.columns where (table_name = 'EXAM_MASTER ' or table_name = 'exam_master') and (column_name='diag_conclusion' or column_name='DIAG_CONCLUSION');
                        if isexist=0 then
                            ALTER TABLE EXAM_MASTER ADD DIAG_CONCLUSION VARCHAR(4000) NULL;
                        end if;
    
                        CREATE OR REPLACE VIEW view_allexamlist AS 
                        SELECT exam_master.heart_rate, exam_master.p_duration, exam_master.pr_interval, 
                        exam_master.qrs_duration, exam_master.qt_interval, exam_master.qtc_interval, 
                        exam_master.p_axis, exam_master.qrs_axis, exam_master.t_axis, 
                        exam_master.regist_date_time, exam_master.req_date_time, 
                        exam_master.order_date_time, exam_master.age, 
                        exam_master.change_status AS change_status_name, exam_master.exam_item, 
                        exam_master.performed_by, exam_master.result_status, 
                        exam_disable_history.disable_date_time, 
                        exam_disable_history.user_id AS disable_user_name, 
                        exam_disable_history.reason, exam_master.fee, 
                        exam_master.currency_unit AS currency_unit_name, exam_master.doctor_advice, 
                        exam_master.priority, exam_master.priority AS priority_name, 
                        exam_master.exam_date_time, exam_master.diag_result, 
                        req_dept_dict.dept_name AS req_dept_name, exam_master.sickbed_no, 
                        exam_master.visit_id, exam_master.patient_source AS patient_source_name, 
                        exam_master.exam_id, exam_master.appoint_id, 
                        exam_master.result_status AS exam_result_status_name, 
                        exam_master.filedelivery_status AS filedelivery_name, 
                        exam_master.upload_status AS upload_name, 
                        exam_master.export_status AS export_name, 
                        exam_master.print_status AS print_name, 
                        exam_master.exam_class AS exam_class_name, 
                        exam_master.exam_item AS exam_item_name, 
                        exam_master.performed_by AS dept_name, exam_master.device_id AS device_name, 
                        user2.user_name AS technician_name, p.patient_id, p.patient_name, 
                        exam_master.req_physician, p.sex AS sex_name, 
                        exam_master.age_unit AS age_unit_name, 
                        user1.user_name AS reporter_name, exam_master.report_date_time, 
                        exam_master.severity AS severity_name, exam_master.record_guid, 
                        exam_master.custom_1, exam_master.custom_2, p.date_of_birth, 
                        race_dict.race_flag AS race_name, exam_master.consultation_purpose,exam_master.chk_date_time,exam_master.diag_conclusion 
                        FROM exam_master
                        LEFT JOIN req_dept_dict ON req_dept_dict.dept_code = exam_master.req_dept
                        LEFT JOIN exam_disable_history ON exam_master.exam_id = exam_disable_history.exam_id
                        left join users user2 on user2.user_id=exam_master.technician
                        left join users user1 on user1.user_id=exam_master.reporter,
                        patient_info p
                        LEFT JOIN sex_dict ON sex_dict.sex_flag = p.sex
                        LEFT JOIN race_dict ON race_dict.race_flag = p.race
                        WHERE p.patient_id = exam_master.patient_id;
                        update VERSION_INFO set version='1.21'; 
                    --//当前已经存在1.21版本时增加Holter相关字段
                    else
                        select exam_class_code into code from exam_class_dict where exam_class_code='3';
                        if code is null then
                            insert into exam_class_dict (SERIAL_NO, EXAM_CLASS_CODE, EXAM_CLASS_NAME, IS_VALID, ITEM_STATUS) VALUES (3, '3', 'Holter ECG', '1', 1);
                        end if;
                        select exam_item_code into code from exam_item_dict where exam_item_code='12';
                        if code is null then
                            INSERT INTO EXAM_ITEM_DICT (SERIAL_NO, EXAM_ITEM_CODE, EXAM_ITEM_NAME, IS_VALID, ITEM_STATUS, CURRENCY_UNIT) VALUES (11, '12', '3-lead Holter ECG', '1', 1, 'USD');
                            INSERT INTO EXAM_CLASS_ITEM_DICT (EXAM_CLASS_CODE, EXAM_ITEM_CODE) VALUES ('3', '12');
                        end if;
                        select exam_item_code into code from exam_item_dict where exam_item_code='13';
                        if code is null then
                            INSERT INTO EXAM_ITEM_DICT (SERIAL_NO, EXAM_ITEM_CODE, EXAM_ITEM_NAME, IS_VALID, ITEM_STATUS, CURRENCY_UNIT) VALUES (12, '13', '12-lead Holter ECG', '1', 1, 'USD');
                            INSERT INTO EXAM_CLASS_ITEM_DICT (EXAM_CLASS_CODE, EXAM_ITEM_CODE) VALUES ('3', '13');
                        end if;
                    end if;
                    --//升级数据库脚本，由1.21升级到1.22版本部分，添加Holter DEMO记录
                    select exam_class_code into code from exam_class_dict where exam_class_code='3';
                    if code is not null then
                        INSERT INTO EXAM_MASTER(EXAM_ID, PERFORMED_BY, EXAM_CLASS, EXAM_ITEM, PATIENT_ID, DEVICE_ID, RESULT_STATUS, RECORD_GUID)VALUES ('200012300007', '1', '3', '12', 'DEMOTest', '1', '2', 'bcef0b62-67f2-4574-bf36-fbf926fd9247');
                        INSERT INTO EXAM_MASTER_ITEM_DATA(EXAM_ID, MEDIA, PATH, DATA_TYPE, GUID)VALUES('200012300007', 1, '/DemoData/20180726_053340_633_{E573E1FA-D7F8-4E69-82DB-1C21D70F6E45}.arc', 'ARC', '82d8ed02-ee86-4642-b086-c9115fd7077e');
                        INSERT INTO EXAM_MASTER_ITEM_DATA(EXAM_ID, MEDIA, PATH, DATA_TYPE, GUID)VALUES('200012300007', 1, '/DemoData/20180726_053340_633_{E573E1FA-D7F8-4E69-82DB-1C21D70F6E45}.xml', 'XML', '82d8ed02-ee86-4642-b086-c9115fd7077e');
                        update VERSION_INFO set version='1.22'; 
                    end if;
                end if;
                --//升级数据库脚本，由1.22升级到1.23版本部分，添加Holter DEMO记录
                ALTER TABLE exam_master ADD requested_procedure_id varchar(64),
                                        ADD sps_start_time timestamp NULL,
                                        ADD scheduled_station_AETitle varchar(64),
                                        ADD scheduled_procedure_step_location varchar(64),
                                        ADD scheduled_protocol_code_meaning varchar(64),
                                        ADD requested_procedure_description varchar(450),
                                        ADD scheduled_procedure_step_description varchar(450),
                                        ADD requested_procedure_code_meaning varchar(64),
                                        ADD scheduled_procedure_step_start_time varchar(64);
                
                drop view  if exists view_allexamlist;
                CREATE OR REPLACE VIEW view_allexamlist AS 
                SELECT exam_master.heart_rate, exam_master.p_duration, exam_master.pr_interval, 
                exam_master.qrs_duration, exam_master.qt_interval, exam_master.qtc_interval, 
                exam_master.p_axis, exam_master.qrs_axis, exam_master.t_axis, 
                exam_master.regist_date_time, exam_master.req_date_time, 
                exam_master.order_date_time, exam_master.age, 
                exam_master.change_status AS change_status_name, exam_master.exam_item, 
                exam_master.performed_by, exam_master.result_status, 
                exam_disable_history.disable_date_time, 
                exam_disable_history.user_id AS disable_user_name, 
                exam_disable_history.reason, exam_master.fee, 
                exam_master.currency_unit AS currency_unit_name, exam_master.doctor_advice, 
                exam_master.priority, exam_master.priority AS priority_name, 
                exam_master.exam_date_time, exam_master.diag_result, 
                req_dept_dict.dept_name AS req_dept_name, exam_master.sickbed_no, 
                exam_master.visit_id, exam_master.patient_source AS patient_source_name, 
                exam_master.exam_id, exam_master.appoint_id, 
                exam_master.result_status AS exam_result_status_name, 
                exam_master.filedelivery_status AS filedelivery_name, 
                exam_master.upload_status AS upload_name, 
                exam_master.export_status AS export_name, 
                exam_master.print_status AS print_name, 
                exam_master.exam_class AS exam_class_name, 
                exam_master.exam_item AS exam_item_name, 
                exam_master.performed_by AS dept_name, exam_master.device_id AS device_name, 
                user2.user_name AS technician_name, p.patient_id, p.patient_name, 
                exam_master.req_physician, p.sex AS sex_name, 
                exam_master.age_unit AS age_unit_name, 
                user1.user_name AS reporter_name, exam_master.report_date_time, 
                exam_master.severity AS severity_name, exam_master.record_guid, 
                exam_master.custom_1, exam_master.custom_2, p.date_of_birth, 
                race_dict.race_flag AS race_name, exam_master.consultation_purpose,exam_master.chk_date_time,exam_master.diag_conclusion,
                exam_master.requested_procedure_id,
                exam_master.sps_start_time,
                exam_master.scheduled_station_AETitle, 
                exam_master.scheduled_procedure_step_location,
                exam_master.scheduled_protocol_code_meaning,
                exam_master.requested_procedure_description,
                exam_master.scheduled_procedure_step_description,
                exam_master.requested_procedure_code_meaning,
                exam_master.scheduled_procedure_step_start_time 
                FROM exam_master
                LEFT JOIN req_dept_dict ON req_dept_dict.dept_code = exam_master.req_dept
                LEFT JOIN exam_disable_history ON exam_master.exam_id = exam_disable_history.exam_id
                left join users user2 on user2.user_id=exam_master.technician
                left join users user1 on user1.user_id=exam_master.reporter,
                patient_info p
                LEFT JOIN sex_dict ON sex_dict.sex_flag = p.sex
                LEFT JOIN race_dict ON race_dict.race_flag = p.race
                WHERE p.patient_id = exam_master.patient_id;
                
                update VERSION_INFO set version='1.23'; 
            end if;
    		--//升级数据库脚本，由1.23升级到1.24版本部分
            ALTER TABLE exam_master ADD scheduled_protocol_code_value varchar(16), 
                                    ADD scheduled_protocol_coding_scheme_designator varchar(16), 
                                    ADD requested_procedure_code_value varchar(16), 
                                    ADD requested_procedure_coding_scheme_designator varchar(16), 
                                    ADD scheduled_procedure_step_id varchar(64), 
                                    ADD referenced_sop_class_uid varchar(64), 
                                    ADD referenced_sop_instance_uid varchar(64);
    
            drop view  if exists view_allexamlist;
            CREATE OR REPLACE VIEW view_allexamlist AS 
            SELECT exam_master.heart_rate, exam_master.p_duration, exam_master.pr_interval, 
            exam_master.qrs_duration, exam_master.qt_interval, exam_master.qtc_interval, 
            exam_master.p_axis, exam_master.qrs_axis, exam_master.t_axis, 
            exam_master.regist_date_time, exam_master.req_date_time, 
            exam_master.order_date_time, exam_master.age, 
            exam_master.change_status AS change_status_name, exam_master.exam_item, 
            exam_master.performed_by, exam_master.result_status, 
            exam_disable_history.disable_date_time, 
            exam_disable_history.user_id AS disable_user_name, 
            exam_disable_history.reason, exam_master.fee, 
            exam_master.currency_unit AS currency_unit_name, exam_master.doctor_advice, 
            exam_master.priority, exam_master.priority AS priority_name, 
            exam_master.exam_date_time, exam_master.diag_result, 
            req_dept_dict.dept_name AS req_dept_name, exam_master.sickbed_no, 
            exam_master.visit_id, exam_master.patient_source AS patient_source_name, 
            exam_master.exam_id, exam_master.appoint_id, 
            exam_master.result_status AS exam_result_status_name, 
            exam_master.filedelivery_status AS filedelivery_name, 
            exam_master.upload_status AS upload_name, 
            exam_master.export_status AS export_name, 
            exam_master.print_status AS print_name, 
            exam_master.exam_class AS exam_class_name, 
            exam_master.exam_item AS exam_item_name, 
            exam_master.performed_by AS dept_name, exam_master.device_id AS device_name, 
            user2.user_name AS technician_name, p.patient_id, p.patient_name, 
            exam_master.req_physician, p.sex AS sex_name, 
            exam_master.age_unit AS age_unit_name, 
            user1.user_name AS reporter_name, exam_master.report_date_time, 
            exam_master.severity AS severity_name, exam_master.record_guid, 
            exam_master.custom_1, exam_master.custom_2, p.date_of_birth, 
            race_dict.race_flag AS race_name, exam_master.consultation_purpose,exam_master.chk_date_time,exam_master.diag_conclusion,
            exam_master.requested_procedure_id,
            exam_master.sps_start_time,
            exam_master.scheduled_station_AETitle, 
            exam_master.scheduled_procedure_step_location,
            exam_master.scheduled_protocol_code_meaning,
            exam_master.requested_procedure_description,
            exam_master.scheduled_procedure_step_description,
            exam_master.requested_procedure_code_meaning,
            exam_master.scheduled_procedure_step_start_time,
            exam_master.scheduled_protocol_code_value,
            exam_master.scheduled_protocol_coding_scheme_designator,
            exam_master.requested_procedure_code_value,
            exam_master.requested_procedure_coding_scheme_designator,
            exam_master.scheduled_procedure_step_id,
            exam_master.referenced_sop_class_uid,
            exam_master.referenced_sop_instance_uid 
            FROM exam_master
            LEFT JOIN req_dept_dict ON req_dept_dict.dept_code = exam_master.req_dept
            LEFT JOIN exam_disable_history ON exam_master.exam_id = exam_disable_history.exam_id
            left join users user2 on user2.user_id=exam_master.technician
            left join users user1 on user1.user_id=exam_master.reporter,
            patient_info p
            LEFT JOIN sex_dict ON sex_dict.sex_flag = p.sex
            LEFT JOIN race_dict ON race_dict.race_flag = p.race
            WHERE p.patient_id = exam_master.patient_id;
    
            update VERSION_INFO set version='1.24'; 
    	end if;
        --//升级数据库脚本，由1.24升级到1.25版本部分
        ALTER TABLE exam_master ADD stress_project_name varchar(32), 
                            ADD stress_total_time varchar(64), 
                            ADD stress_exercise_total_time varchar(64), 
                            ADD stress_resting_hr varchar(64), 
                            ADD stress_hr_max varchar(64), 
                            ADD stress_resting_sbp varchar(64),
                            ADD stress_resting_dbp varchar(64),
                            ADD stress_sbp_max varchar(64),
                            ADD stress_dbp_max varchar(64),
                            ADD stress_rpp_max varchar(64),
                            ADD stress_stop_reason varchar(4000),
                            ADD stress_st_max varchar(64),
                            ADD stress_st_max_time varchar(64),
                            ADD stress_st_min varchar(64),
                            ADD stress_st_min_time varchar(64),
                            ADD stress_st_change varchar(64),
                            ADD stress_st_change_time varchar(64),
                            ADD stress_mets_max varchar(64),
                            ADD stress_duke varchar(64),
                            ADD stress_fai1 varchar(64),
                            ADD stress_fai2 varchar(64);
    
        drop view  if exists view_allexamlist;
        CREATE OR REPLACE VIEW view_allexamlist AS 
        SELECT exam_master.heart_rate, exam_master.p_duration, exam_master.pr_interval, 
        exam_master.qrs_duration, exam_master.qt_interval, exam_master.qtc_interval, 
        exam_master.p_axis, exam_master.qrs_axis, exam_master.t_axis, 
        exam_master.regist_date_time, exam_master.req_date_time, 
        exam_master.order_date_time, exam_master.age, 
        exam_master.change_status AS change_status_name, exam_master.exam_item, 
        exam_master.performed_by, exam_master.result_status, 
        exam_disable_history.disable_date_time, 
        exam_disable_history.user_id AS disable_user_name, 
        exam_disable_history.reason, exam_master.fee, 
        exam_master.currency_unit AS currency_unit_name, exam_master.doctor_advice, 
        exam_master.priority, exam_master.priority AS priority_name, 
        exam_master.exam_date_time, exam_master.diag_result, 
        req_dept_dict.dept_name AS req_dept_name, exam_master.sickbed_no, 
        exam_master.visit_id, exam_master.patient_source AS patient_source_name, 
        exam_master.exam_id, exam_master.appoint_id, 
        exam_master.result_status AS exam_result_status_name, 
        exam_master.filedelivery_status AS filedelivery_name, 
        exam_master.upload_status AS upload_name, 
        exam_master.export_status AS export_name, 
        exam_master.print_status AS print_name, 
        exam_master.exam_class AS exam_class_name, 
        exam_master.exam_item AS exam_item_name, 
        exam_master.performed_by AS dept_name, exam_master.device_id AS device_name, 
        user2.user_name AS technician_name, p.patient_id, p.patient_name, 
        exam_master.req_physician, p.sex AS sex_name, 
        exam_master.age_unit AS age_unit_name, 
        user1.user_name AS reporter_name, exam_master.report_date_time, 
        exam_master.severity AS severity_name, exam_master.record_guid, 
        exam_master.custom_1, exam_master.custom_2, p.date_of_birth, 
        race_dict.race_flag AS race_name, exam_master.consultation_purpose,exam_master.chk_date_time,exam_master.diag_conclusion,
        exam_master.requested_procedure_id,
        exam_master.sps_start_time,
        exam_master.scheduled_station_AETitle, 
        exam_master.scheduled_procedure_step_location,
        exam_master.scheduled_protocol_code_meaning,
        exam_master.requested_procedure_description,
        exam_master.scheduled_procedure_step_description,
        exam_master.requested_procedure_code_meaning,
        exam_master.scheduled_procedure_step_start_time,
        exam_master.scheduled_protocol_code_value,
        exam_master.scheduled_protocol_coding_scheme_designator,
        exam_master.requested_procedure_code_value,
        exam_master.requested_procedure_coding_scheme_designator,
        exam_master.scheduled_procedure_step_id,
        exam_master.referenced_sop_class_uid,
        exam_master.referenced_sop_instance_uid,
        exam_master.stress_project_name, 
        exam_master.stress_total_time, 
        exam_master.stress_exercise_total_time, 
        exam_master.stress_resting_hr, 
        exam_master.stress_hr_max, 
        exam_master.stress_resting_sbp,
        exam_master.stress_resting_dbp,
        exam_master.stress_sbp_max,
        exam_master.stress_dbp_max,
        exam_master.stress_rpp_max,
        exam_master.stress_stop_reason,
        exam_master.stress_st_max,
        exam_master.stress_st_max_time,
        exam_master.stress_st_min,
        exam_master.stress_st_min_time,
        exam_master.stress_st_change,
        exam_master.stress_st_change_time,
        exam_master.stress_mets_max,
        exam_master.stress_duke,
        exam_master.stress_fai1,
        exam_master.stress_fai2
        FROM exam_master
        LEFT JOIN req_dept_dict ON req_dept_dict.dept_code = exam_master.req_dept
        LEFT JOIN exam_disable_history ON exam_master.exam_id = exam_disable_history.exam_id
        left join users user2 on user2.user_id=exam_master.technician
        left join users user1 on user1.user_id=exam_master.reporter,
        patient_info p
        LEFT JOIN sex_dict ON sex_dict.sex_flag = p.sex
        LEFT JOIN race_dict ON race_dict.race_flag = p.race
        WHERE p.patient_id = exam_master.patient_id;
        
        update VERSION_INFO set version='1.25'; 
    end if;
    return '0';
end;
$$;


ALTER FUNCTION public.sp_upgrade() OWNER TO postgres;

SET default_tablespace = '';

--
-- Name: added_right_of_user; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.added_right_of_user (
    user_id character varying(16) NOT NULL,
    right_id integer NOT NULL,
    is_allow integer NOT NULL
);


ALTER TABLE public.added_right_of_user OWNER TO postgres;

--
-- Name: age_unit_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.age_unit_dict (
    serial_no integer NOT NULL,
    unit_code character varying(10) NOT NULL,
    age_unit_name character varying(20) NOT NULL,
    is_default character varying(1) NOT NULL
);


ALTER TABLE public.age_unit_dict OWNER TO postgres;

--
-- Name: body_height_unit_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.body_height_unit_dict (
    serial_no integer NOT NULL,
    unit_code character varying(10) NOT NULL,
    body_height_unit_name character varying(20) NOT NULL,
    is_default character varying(1) NOT NULL
);


ALTER TABLE public.body_height_unit_dict OWNER TO postgres;

--
-- Name: body_weight_unit_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.body_weight_unit_dict (
    serial_no integer NOT NULL,
    unit_code character varying(10) NOT NULL,
    body_weight_unit_name character varying(20) NOT NULL,
    is_default character varying(1) NOT NULL
);


ALTER TABLE public.body_weight_unit_dict OWNER TO postgres;

--
-- Name: call_status_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.call_status_dict (
    serial_no integer NOT NULL,
    call_code character varying(30) NOT NULL,
    call_name character varying(30) NOT NULL
);


ALTER TABLE public.call_status_dict OWNER TO postgres;

--
-- Name: change_status_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.change_status_dict (
    serial_no integer NOT NULL,
    change_code character varying(30) NOT NULL,
    change_name character varying(30) NOT NULL
);


ALTER TABLE public.change_status_dict OWNER TO postgres;

--
-- Name: client_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.client_dict (
    serial_no integer NOT NULL,
    client_ip character varying(50),
    serial_number character varying(50),
    memo character varying(300)
);


ALTER TABLE public.client_dict OWNER TO postgres;

--
-- Name: client_dict_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.client_dict_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.client_dict_serial_no_seq OWNER TO postgres;

--
-- Name: client_dict_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.client_dict_serial_no_seq OWNED BY public.client_dict.serial_no;


--
-- Name: collection_type_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.collection_type_dict (
    serial_no integer NOT NULL,
    type_name character varying(100)
);


ALTER TABLE public.collection_type_dict OWNER TO postgres;

--
-- Name: collection_type_dict_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.collection_type_dict_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.collection_type_dict_serial_no_seq OWNER TO postgres;

--
-- Name: collection_type_dict_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.collection_type_dict_serial_no_seq OWNED BY public.collection_type_dict.serial_no;


--
-- Name: consult_exam_id_of_users; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.consult_exam_id_of_users (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    user_id character varying(16) NOT NULL
);


ALTER TABLE public.consult_exam_id_of_users OWNER TO postgres;

--
-- Name: consult_exam_id_of_users_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.consult_exam_id_of_users_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.consult_exam_id_of_users_serial_no_seq OWNER TO postgres;

--
-- Name: consult_exam_id_of_users_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.consult_exam_id_of_users_serial_no_seq OWNED BY public.consult_exam_id_of_users.serial_no;


--
-- Name: consultation_status_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.consultation_status_dict (
    serial_no integer NOT NULL,
    consultation_code character varying(30) NOT NULL,
    consultation_name character varying(30) NOT NULL
);


ALTER TABLE public.consultation_status_dict OWNER TO postgres;

--
-- Name: currency_unit_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.currency_unit_dict (
    serial_no integer NOT NULL,
    unit_code character varying(3) NOT NULL,
    currency_unit_name character varying(20) NOT NULL,
    is_default character varying(1) NOT NULL
);


ALTER TABLE public.currency_unit_dict OWNER TO postgres;

--
-- Name: custom_title; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.custom_title (
    custom_title_code character varying(1) NOT NULL,
    custom_title_name character varying(100)
);


ALTER TABLE public.custom_title OWNER TO postgres;

--
-- Name: dept_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.dept_dict (
    serial_no integer NOT NULL,
    dept_code character varying(8) NOT NULL,
    dept_name character varying(30) NOT NULL,
    phone_number character varying(30),
    outp_or_inp character varying(1) NOT NULL,
    item_status integer NOT NULL,
    dept_level integer NOT NULL,
    is_valid integer NOT NULL
);


ALTER TABLE public.dept_dict OWNER TO postgres;

--
-- Name: dept_exam_item_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.dept_exam_item_dict (
    dept_code character varying(8) NOT NULL,
    exam_class_code character varying(1) NOT NULL,
    exam_item_code character varying(1) NOT NULL
);


ALTER TABLE public.dept_exam_item_dict OWNER TO postgres;

--
-- Name: dept_level_relation; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.dept_level_relation (
    serial_no integer NOT NULL,
    current_dept_code character varying(8) NOT NULL,
    upper_dept_code character varying(8)
);


ALTER TABLE public.dept_level_relation OWNER TO postgres;

--
-- Name: dept_level_relation_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.dept_level_relation_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.dept_level_relation_serial_no_seq OWNER TO postgres;

--
-- Name: dept_level_relation_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.dept_level_relation_serial_no_seq OWNED BY public.dept_level_relation.serial_no;


--
-- Name: dept_oi_attr_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.dept_oi_attr_dict (
    oi_attr_code character varying(1) NOT NULL,
    oi_attr_name character varying(30) NOT NULL
);


ALTER TABLE public.dept_oi_attr_dict OWNER TO postgres;

--
-- Name: diagsync_status_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.diagsync_status_dict (
    serial_no integer NOT NULL,
    diagsync_code character varying(30) NOT NULL,
    diagsync_name character varying(30) NOT NULL
);


ALTER TABLE public.diagsync_status_dict OWNER TO postgres;

--
-- Name: ecg_devices_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.ecg_devices_dict (
    device_id character varying(15) NOT NULL,
    dept_code character varying(8) NOT NULL,
    device_name character varying(30) NOT NULL,
    device_modle character varying(30),
    memo character varying(100),
    device_ip character varying(15),
    device_status character varying(50),
    item_status integer NOT NULL
);


ALTER TABLE public.ecg_devices_dict OWNER TO postgres;

--
-- Name: exam_appoints; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_appoints (
    id integer NOT NULL,
    appoint_id character varying(64) NOT NULL,
    performed_by character varying(8) NOT NULL,
    exam_class character varying(1) NOT NULL,
    exam_item character varying(2) NOT NULL,
    patient_id character varying(64),
    patient_name character varying(64),
    sex character varying(1),
    date_of_birth timestamp without time zone,
    race character varying(20),
    unit character varying(200),
    mailing_address character varying(200),
    zip_code character varying(6),
    phone_number character varying(30),
    age integer,
    age_unit character varying(10),
    body_height integer,
    body_height_unit character varying(10),
    body_weight integer,
    body_weight_unit character varying(10),
    systolic_pressure integer,
    diastolic_pressure integer,
    pressure_unit character varying(10),
    exam_reason character varying(200),
    doctor_advice character varying(200),
    clin_symp character varying(400),
    phys_sign character varying(400),
    relevant_lab_test character varying(200),
    relevant_diag character varying(400),
    patient_source character varying(1),
    visit_id character varying(64),
    ward_no character varying(32),
    sickbed_no character varying(32),
    req_date_time timestamp without time zone,
    req_dept_name character varying(30),
    req_dept character varying(8),
    req_physician character varying(64),
    req_memo character varying(400),
    result_status character varying(1),
    custom_1 character varying(100),
    custom_2 character varying(100),
    medicine_history character varying(400),
    patient_statement character varying(400),
    disease_history character varying(400),
    priority character varying(1),
    fee numeric(10,2),
    currency_unit character varying(3)
);


ALTER TABLE public.exam_appoints OWNER TO postgres;

--
-- Name: exam_appoints_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_appoints_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_appoints_id_seq OWNER TO postgres;

--
-- Name: exam_appoints_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_appoints_id_seq OWNED BY public.exam_appoints.id;


--
-- Name: exam_class_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_class_dict (
    serial_no integer NOT NULL,
    exam_class_code character varying(1) NOT NULL,
    exam_class_name character varying(40) NOT NULL,
    is_valid character varying(1) NOT NULL,
    item_status integer NOT NULL
);


ALTER TABLE public.exam_class_dict OWNER TO postgres;

--
-- Name: exam_class_item_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_class_item_dict (
    exam_class_code character varying(1) NOT NULL,
    exam_item_code character varying(2) NOT NULL
);


ALTER TABLE public.exam_class_item_dict OWNER TO postgres;

--
-- Name: exam_collect_data; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_collect_data (
    serial_no integer NOT NULL,
    exam_id character varying(15),
    media integer NOT NULL,
    filepath character varying(256),
    data_type character varying(10),
    guid character varying(50)
);


ALTER TABLE public.exam_collect_data OWNER TO postgres;

--
-- Name: exam_collect_data_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_collect_data_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_collect_data_serial_no_seq OWNER TO postgres;

--
-- Name: exam_collect_data_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_collect_data_serial_no_seq OWNED BY public.exam_collect_data.serial_no;


--
-- Name: exam_diagnosis_history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_diagnosis_history (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    report_date_time timestamp without time zone NOT NULL,
    user_id character varying(16) NOT NULL,
    ca_signature character varying(6000),
    electronic_stamp bytea,
    diag_result character varying(4000),
    datetime_stamp character varying(2000),
    usercertid character varying(500)
);


ALTER TABLE public.exam_diagnosis_history OWNER TO postgres;

--
-- Name: exam_diagnosis_history_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_diagnosis_history_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_diagnosis_history_serial_no_seq OWNER TO postgres;

--
-- Name: exam_diagnosis_history_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_diagnosis_history_serial_no_seq OWNED BY public.exam_diagnosis_history.serial_no;


--
-- Name: exam_disable_history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_disable_history (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    disable_date_time timestamp without time zone NOT NULL,
    user_id character varying(16) NOT NULL,
    reason character varying(400)
);


ALTER TABLE public.exam_disable_history OWNER TO postgres;

--
-- Name: exam_disable_history_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_disable_history_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_disable_history_serial_no_seq OWNER TO postgres;

--
-- Name: exam_disable_history_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_disable_history_serial_no_seq OWNED BY public.exam_disable_history.serial_no;


--
-- Name: exam_download_history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_download_history (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    download_date_time timestamp without time zone NOT NULL,
    user_id character varying(16) NOT NULL
);


ALTER TABLE public.exam_download_history OWNER TO postgres;

--
-- Name: exam_download_history_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_download_history_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_download_history_serial_no_seq OWNER TO postgres;

--
-- Name: exam_download_history_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_download_history_serial_no_seq OWNED BY public.exam_download_history.serial_no;


--
-- Name: exam_export_history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_export_history (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    export_date_time timestamp without time zone NOT NULL,
    user_id character varying(16) NOT NULL,
    format character varying(10) NOT NULL
);


ALTER TABLE public.exam_export_history OWNER TO postgres;

--
-- Name: exam_export_history_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_export_history_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_export_history_serial_no_seq OWNER TO postgres;

--
-- Name: exam_export_history_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_export_history_serial_no_seq OWNED BY public.exam_export_history.serial_no;


--
-- Name: exam_id_serial; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_id_serial (
    serial_no integer NOT NULL,
    date timestamp without time zone NOT NULL,
    queue_serial_number integer NOT NULL
);


ALTER TABLE public.exam_id_serial OWNER TO postgres;

--
-- Name: exam_id_serial_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_id_serial_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_id_serial_serial_no_seq OWNER TO postgres;

--
-- Name: exam_id_serial_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_id_serial_serial_no_seq OWNED BY public.exam_id_serial.serial_no;


--
-- Name: exam_item_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_item_dict (
    serial_no integer NOT NULL,
    exam_item_code character varying(2) NOT NULL,
    exam_item_name character varying(60) NOT NULL,
    is_valid character varying(1) NOT NULL,
    item_status integer NOT NULL,
    exam_item_fee numeric(10,2),
    currency_unit character varying(3)
);


ALTER TABLE public.exam_item_dict OWNER TO postgres;

--
-- Name: exam_manually_match; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_manually_match (
    serial_no integer NOT NULL,
    appoint_id character varying(64),
    exam_id character varying(15),
    performed_by character varying(8) NOT NULL,
    exam_class character varying(1) NOT NULL,
    exam_item character varying(2) NOT NULL,
    patient_id character varying(64),
    name character varying(64),
    sex character varying(1),
    date_of_birth timestamp without time zone,
    age integer,
    age_unit character varying(10),
    visit_id character varying(64),
    device_id character varying(15) NOT NULL,
    exam_date_time timestamp without time zone,
    cause character varying(100) NOT NULL,
    guid character varying(36) NOT NULL,
    result_status character varying(1) NOT NULL
);


ALTER TABLE public.exam_manually_match OWNER TO postgres;

--
-- Name: exam_manually_match_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_manually_match_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_manually_match_serial_no_seq OWNER TO postgres;

--
-- Name: exam_manually_match_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_manually_match_serial_no_seq OWNED BY public.exam_manually_match.serial_no;


--
-- Name: exam_master; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_master (
    appoint_id character varying(64),
    exam_id character varying(15) NOT NULL,
    performed_by character varying(8) NOT NULL,
    exam_class character varying(1) NOT NULL,
    exam_item character varying(2) NOT NULL,
    patient_id character varying(64) NOT NULL,
    unit character varying(200),
    mailing_address character varying(200),
    zip_code character varying(6),
    phone_number character varying(30),
    age integer,
    age_unit character varying(10),
    body_height integer,
    body_height_unit character varying(10),
    body_weight integer,
    body_weight_unit character varying(10),
    systolic_pressure integer,
    diastolic_pressure integer,
    pressure_unit character varying(10),
    exam_reason character varying(200),
    doctor_advice character varying(200),
    clin_symp character varying(400),
    phys_sign character varying(400),
    relevant_lab_test character varying(200),
    relevant_diag character varying(400),
    patient_source character varying(1),
    visit_id character varying(64),
    ward_no character varying(32),
    sickbed_no character varying(32),
    req_date_time timestamp without time zone,
    req_dept_name character varying(30),
    req_dept character varying(8),
    req_physician character varying(64),
    req_memo character varying(400),
    device_id character varying(15),
    exam_date_time timestamp without time zone,
    technician character varying(16),
    report_date_time timestamp without time zone,
    reporter character varying(16),
    clin_diag character varying(100),
    result_status character varying(1),
    custom_1 character varying(100),
    custom_2 character varying(100),
    medicine_history character varying(400),
    patient_statement character varying(400),
    disease_history character varying(400),
    regist_user_id character varying(16),
    regist_date_time timestamp without time zone,
    order_date_time timestamp without time zone,
    severity character varying(30),
    pacemake character varying(1),
    print_status character varying(30) DEFAULT 'UNPRINTED'::character varying,
    reason_statements character varying(4000),
    diag_result character varying(4000),
    queue_serial_number character varying(20),
    call_status character varying(30) DEFAULT 'WAITING'::character varying,
    consultation_status character varying(30) DEFAULT 'NONCONSULT'::character varying,
    upload_status character varying(30) DEFAULT 'UNUPLOADED'::character varying,
    export_status character varying(30) DEFAULT 'UNEXPORTED'::character varying,
    change_status character varying(30) DEFAULT 'UNCHANGED'::character varying,
    filechange_status character varying(30) DEFAULT 'UNCHANGED'::character varying,
    diagsync_status character varying(30),
    filedelivery_status character varying(30) DEFAULT 'UNDELIVERIED'::character varying,
    heart_rate integer,
    p_duration integer,
    pr_interval integer,
    qrs_duration integer,
    qt_interval integer,
    qtc_interval integer,
    p_axis integer,
    qrs_axis integer,
    t_axis integer,
    sv1 integer,
    sv2 integer,
    rv5 integer,
    rv6 integer,
    file_guid character varying(64),
    record_guid character varying(64) NOT NULL,
    priority character varying(1),
    fee numeric(10,2),
    currency_unit character varying(3),
    consultation_purpose character varying(400),
    req_consultation_physician character varying(16),
    req_consultation_date_time timestamp without time zone,
    match_style character varying(30) DEFAULT 'AUTO'::character varying,
    match_upload_datetime timestamp without time zone,
    public_key character varying(300),
    digital_signature character varying(450),
    ca_signature character varying(6000),
    datetime_stamp character varying(2000),
    usercertid character varying(500),
    electronic_stamp bytea,
    chk_date_time timestamp without time zone,
    diag_conclusion character varying(4000),
    requested_procedure_id character varying(64),
    sps_start_time timestamp without time zone,
    scheduled_station_aetitle character varying(64),
    scheduled_procedure_step_location character varying(64),
    scheduled_protocol_code_meaning character varying(64),
    requested_procedure_description character varying(450),
    scheduled_procedure_step_description character varying(450),
    requested_procedure_code_meaning character varying(64),
    scheduled_procedure_step_start_time character varying(64),
    scheduled_protocol_code_value character varying(16),
    scheduled_protocol_coding_scheme_designator character varying(16),
    requested_procedure_code_value character varying(16),
    requested_procedure_coding_scheme_designator character varying(16),
    scheduled_procedure_step_id character varying(64),
    referenced_sop_class_uid character varying(64),
    referenced_sop_instance_uid character varying(64),
    stress_project_name character varying(32),
    stress_total_time character varying(64),
    stress_exercise_total_time character varying(64),
    stress_resting_hr character varying(64),
    stress_hr_max character varying(64),
    stress_resting_sbp character varying(64),
    stress_resting_dbp character varying(64),
    stress_sbp_max character varying(64),
    stress_dbp_max character varying(64),
    stress_rpp_max character varying(64),
    stress_stop_reason character varying(4000),
    stress_st_max character varying(64),
    stress_st_max_time character varying(64),
    stress_st_min character varying(64),
    stress_st_min_time character varying(64),
    stress_st_change character varying(64),
    stress_st_change_time character varying(64),
    stress_mets_max character varying(64),
    stress_duke character varying(64),
    stress_fai1 character varying(64),
    stress_fai2 character varying(64)
);


ALTER TABLE public.exam_master OWNER TO postgres;

--
-- Name: exam_master_item_data; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_master_item_data (
    serial_no integer NOT NULL,
    exam_id character varying(15),
    media integer NOT NULL,
    path character varying(256),
    data_type character varying(3),
    guid character varying(36)
);


ALTER TABLE public.exam_master_item_data OWNER TO postgres;

--
-- Name: exam_master_item_data_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_master_item_data_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_master_item_data_serial_no_seq OWNER TO postgres;

--
-- Name: exam_master_item_data_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_master_item_data_serial_no_seq OWNED BY public.exam_master_item_data.serial_no;


--
-- Name: exam_measure_history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_measure_history (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    modify_measure_date_time timestamp without time zone NOT NULL,
    user_id character varying(16) NOT NULL
);


ALTER TABLE public.exam_measure_history OWNER TO postgres;

--
-- Name: exam_measure_history_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_measure_history_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_measure_history_serial_no_seq OWNER TO postgres;

--
-- Name: exam_measure_history_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_measure_history_serial_no_seq OWNED BY public.exam_measure_history.serial_no;


--
-- Name: exam_patient_history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_patient_history (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    modify_patient_date_time timestamp without time zone NOT NULL,
    user_id character varying(16) NOT NULL
);


ALTER TABLE public.exam_patient_history OWNER TO postgres;

--
-- Name: exam_patient_history_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_patient_history_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_patient_history_serial_no_seq OWNER TO postgres;

--
-- Name: exam_patient_history_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_patient_history_serial_no_seq OWNED BY public.exam_patient_history.serial_no;


--
-- Name: exam_print_history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_print_history (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    print_date_time timestamp without time zone NOT NULL,
    user_id character varying(16) NOT NULL
);


ALTER TABLE public.exam_print_history OWNER TO postgres;

--
-- Name: exam_print_history_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_print_history_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_print_history_serial_no_seq OWNER TO postgres;

--
-- Name: exam_print_history_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_print_history_serial_no_seq OWNED BY public.exam_print_history.serial_no;


--
-- Name: exam_priority_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_priority_dict (
    serial_no integer NOT NULL,
    priority_code character varying(1) NOT NULL,
    priority_name character varying(20) NOT NULL
);


ALTER TABLE public.exam_priority_dict OWNER TO postgres;

--
-- Name: exam_reading_history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_reading_history (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    reading_date_time timestamp without time zone NOT NULL,
    user_id character varying(16) NOT NULL
);


ALTER TABLE public.exam_reading_history OWNER TO postgres;

--
-- Name: exam_reading_history_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_reading_history_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_reading_history_serial_no_seq OWNER TO postgres;

--
-- Name: exam_reading_history_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_reading_history_serial_no_seq OWNED BY public.exam_reading_history.serial_no;


--
-- Name: exam_reason_history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_reason_history (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    modify_reason_date_time timestamp without time zone NOT NULL,
    user_id character varying(16) NOT NULL,
    reason_statements character varying(4000)
);


ALTER TABLE public.exam_reason_history OWNER TO postgres;

--
-- Name: exam_reason_history_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_reason_history_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_reason_history_serial_no_seq OWNER TO postgres;

--
-- Name: exam_reason_history_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_reason_history_serial_no_seq OWNED BY public.exam_reason_history.serial_no;


--
-- Name: exam_record_collection; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_record_collection (
    appoint_id character varying(64),
    exam_id character varying(15) NOT NULL,
    performed_by character varying(8) NOT NULL,
    exam_class character varying(1) NOT NULL,
    exam_item character varying(2) NOT NULL,
    patient_id character varying(64),
    unit character varying(200),
    mailing_address character varying(200),
    zip_code character varying(6),
    phone_number character varying(30),
    age integer,
    age_unit character varying(10),
    body_height integer,
    body_height_unit character varying(10),
    body_weight integer,
    body_weight_unit character varying(10),
    systolic_pressure integer,
    diastolic_pressure integer,
    pressure_unit character varying(10),
    exam_reason character varying(200),
    doctor_advice character varying(200),
    clin_symp character varying(400),
    phys_sign character varying(400),
    relevant_lab_test character varying(200),
    relevant_diag character varying(400),
    patient_source character varying(1),
    visit_id character varying(64),
    ward_no character varying(32),
    sickbed_no character varying(32),
    req_date_time timestamp without time zone,
    req_dept_name character varying(30),
    req_physician character varying(64),
    req_memo character varying(400),
    device_id character varying(15),
    exam_date_time timestamp without time zone,
    technician character varying(16),
    report_date_time timestamp without time zone,
    reporter character varying(16),
    clin_diag character varying(100),
    result_status character varying(1),
    custom_1 character varying(100),
    custom_2 character varying(100),
    medicine_history character varying(400),
    patient_statement character varying(400),
    disease_history character varying(400),
    regist_user_id character varying(16),
    regist_date_time timestamp without time zone,
    order_date_time timestamp without time zone,
    severity character varying(30),
    pacemake character varying(1),
    print_status character varying(30),
    reason_statements character varying(4000),
    diag_result character varying(4000),
    queue_serial_number character varying(20),
    call_status character varying(30),
    consultation_status character varying(30),
    upload_status character varying(30),
    export_status character varying(30),
    change_status character varying(30),
    diagsync_status character varying(30),
    filedelivery_status character varying(30),
    heart_rate integer,
    p_duration integer,
    pr_interval integer,
    qrs_duration integer,
    qt_interval integer,
    qtc_interval integer,
    p_axis integer,
    qrs_axis integer,
    t_axis integer,
    file_guid character varying(64),
    record_guid character varying(64) NOT NULL,
    priority character varying(1),
    fee numeric(10,2),
    currency_unit character varying(3),
    consultation_purpose character varying(400),
    req_consultation_physician character varying(16),
    req_consultation_date_time timestamp without time zone,
    public_key character varying(300),
    collecttype character varying(100),
    digital_signature character varying(450),
    req_dept character varying(8),
    collect_time timestamp without time zone,
    patient_name character varying(100),
    date_of_birth timestamp without time zone,
    race character varying(20),
    sex character varying(2)
);


ALTER TABLE public.exam_record_collection OWNER TO postgres;

--
-- Name: exam_result_status_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_result_status_dict (
    exam_result_status_code character varying(1) NOT NULL,
    exam_result_status_name character varying(50)
);


ALTER TABLE public.exam_result_status_dict OWNER TO postgres;

--
-- Name: exam_savereport_history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_savereport_history (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    savereport_date_time timestamp without time zone NOT NULL,
    user_id character varying(16) NOT NULL,
    format character varying(10) NOT NULL
);


ALTER TABLE public.exam_savereport_history OWNER TO postgres;

--
-- Name: exam_savereport_history_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_savereport_history_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_savereport_history_serial_no_seq OWNER TO postgres;

--
-- Name: exam_savereport_history_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_savereport_history_serial_no_seq OWNED BY public.exam_savereport_history.serial_no;


--
-- Name: exam_upload_history; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exam_upload_history (
    serial_no integer NOT NULL,
    exam_id character varying(15) NOT NULL,
    upload_date_time timestamp without time zone NOT NULL,
    user_id character varying(16) NOT NULL
);


ALTER TABLE public.exam_upload_history OWNER TO postgres;

--
-- Name: exam_upload_history_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exam_upload_history_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exam_upload_history_serial_no_seq OWNER TO postgres;

--
-- Name: exam_upload_history_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exam_upload_history_serial_no_seq OWNED BY public.exam_upload_history.serial_no;


--
-- Name: exercise_ecg_code; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.exercise_ecg_code (
    code character varying(20) NOT NULL,
    id integer NOT NULL,
    is_valid boolean,
    serial_number character varying(50) NOT NULL
);


ALTER TABLE public.exercise_ecg_code OWNER TO postgres;

--
-- Name: exercise_ecg_code_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.exercise_ecg_code_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.exercise_ecg_code_id_seq OWNER TO postgres;

--
-- Name: exercise_ecg_code_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.exercise_ecg_code_id_seq OWNED BY public.exercise_ecg_code.id;


--
-- Name: export_status_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.export_status_dict (
    serial_no integer NOT NULL,
    export_code character varying(30) NOT NULL,
    export_name character varying(30) NOT NULL
);


ALTER TABLE public.export_status_dict OWNER TO postgres;

--
-- Name: filedelivery_status_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.filedelivery_status_dict (
    serial_no integer NOT NULL,
    filedelivery_code character varying(30) NOT NULL,
    filedelivery_name character varying(30) NOT NULL
);


ALTER TABLE public.filedelivery_status_dict OWNER TO postgres;

--
-- Name: in_diagnosing; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.in_diagnosing (
    exam_id character varying(15) NOT NULL,
    user_id character varying(16),
    user_ip character varying(50),
    bak_status character varying(1)
);


ALTER TABLE public.in_diagnosing OWNER TO postgres;

--
-- Name: item_status_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.item_status_dict (
    status_code integer NOT NULL,
    status_name character varying(50)
);


ALTER TABLE public.item_status_dict OWNER TO postgres;

--
-- Name: key_info; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.key_info (
    register_code character varying(44) NOT NULL,
    register_date character varying(50) NOT NULL,
    expired_date character varying(50),
    registered_number character varying(50),
    identity_code character varying(50),
    is_valid integer NOT NULL
);


ALTER TABLE public.key_info OWNER TO postgres;

--
-- Name: match_style_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.match_style_dict (
    serial_no integer NOT NULL,
    match_style_code character varying(30) NOT NULL,
    match_style_name character varying(30) NOT NULL
);


ALTER TABLE public.match_style_dict OWNER TO postgres;

--
-- Name: media_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.media_dict (
    id integer NOT NULL,
    media_name character varying(16) NOT NULL,
    media_type character varying(5) NOT NULL,
    host_name character varying(15),
    port character varying(5),
    user_name character varying(64),
    user_pwd character varying(64),
    current_media character varying(1)
);


ALTER TABLE public.media_dict OWNER TO postgres;

--
-- Name: media_dict_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.media_dict_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.media_dict_id_seq OWNER TO postgres;

--
-- Name: media_dict_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.media_dict_id_seq OWNED BY public.media_dict.id;


--
-- Name: message_group; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.message_group (
    group_id integer NOT NULL,
    group_name character varying(100) NOT NULL,
    create_by character varying(16) NOT NULL
);


ALTER TABLE public.message_group OWNER TO postgres;

--
-- Name: message_group_of_user; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.message_group_of_user (
    user_id character varying(16) NOT NULL,
    group_id integer NOT NULL
);


ALTER TABLE public.message_group_of_user OWNER TO postgres;

--
-- Name: message_records; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.message_records (
    serial_no integer NOT NULL,
    src_user_id character varying(16) NOT NULL,
    dest_user_id character varying(16) NOT NULL,
    group_id integer,
    message_number character varying(30) NOT NULL,
    message_type integer NOT NULL,
    message_content character varying(400),
    create_date timestamp without time zone NOT NULL,
    is_valid integer NOT NULL
);


ALTER TABLE public.message_records OWNER TO postgres;

--
-- Name: message_records_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.message_records_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.message_records_serial_no_seq OWNER TO postgres;

--
-- Name: message_records_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.message_records_serial_no_seq OWNED BY public.message_records.serial_no;


--
-- Name: message_type_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.message_type_dict (
    message_type_code integer NOT NULL,
    message_type_name character varying(50) NOT NULL
);


ALTER TABLE public.message_type_dict OWNER TO postgres;

--
-- Name: pacemaker_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.pacemaker_dict (
    serial_no integer NOT NULL,
    pacemaker_code character varying(1) NOT NULL,
    pacemaker_name character varying(20) NOT NULL
);


ALTER TABLE public.pacemaker_dict OWNER TO postgres;

--
-- Name: patient_id_serial; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.patient_id_serial (
    serial_no integer NOT NULL,
    date timestamp without time zone NOT NULL,
    queue_serial_number integer NOT NULL
);


ALTER TABLE public.patient_id_serial OWNER TO postgres;

--
-- Name: patient_id_serial_serial_no_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.patient_id_serial_serial_no_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.patient_id_serial_serial_no_seq OWNER TO postgres;

--
-- Name: patient_id_serial_serial_no_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.patient_id_serial_serial_no_seq OWNED BY public.patient_id_serial.serial_no;


--
-- Name: patient_info; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.patient_info (
    patient_id character varying(64) NOT NULL,
    patient_name character varying(64),
    sex character varying(1),
    date_of_birth timestamp without time zone,
    race character varying(20),
    unit character varying(200),
    mailing_address character varying(200),
    zip_code character varying(6),
    phone_number character varying(30),
    item_status integer NOT NULL
);


ALTER TABLE public.patient_info OWNER TO postgres;

--
-- Name: patient_source_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.patient_source_dict (
    serial_no integer NOT NULL,
    patient_source_code character varying(1) NOT NULL,
    patient_source_name character varying(30) NOT NULL
);


ALTER TABLE public.patient_source_dict OWNER TO postgres;

--
-- Name: pressure_unit_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.pressure_unit_dict (
    serial_no integer NOT NULL,
    unit_code character varying(10) NOT NULL,
    pressure_unit_name character varying(20) NOT NULL,
    is_default character varying(1) NOT NULL
);


ALTER TABLE public.pressure_unit_dict OWNER TO postgres;

--
-- Name: print_status_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.print_status_dict (
    serial_no integer NOT NULL,
    print_code character varying(30) NOT NULL,
    print_name character varying(30) NOT NULL
);


ALTER TABLE public.print_status_dict OWNER TO postgres;

--
-- Name: race_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.race_dict (
    serial_no integer NOT NULL,
    race_name character varying(20) NOT NULL,
    race_flag character varying(20) NOT NULL
);


ALTER TABLE public.race_dict OWNER TO postgres;

--
-- Name: reportformat_info; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.reportformat_info (
    reportformat integer NOT NULL,
    memo character varying(100)
);


ALTER TABLE public.reportformat_info OWNER TO postgres;

--
-- Name: req_dept_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.req_dept_dict (
    serial_no integer NOT NULL,
    dept_code character varying(8) NOT NULL,
    dept_name character varying(30) NOT NULL,
    is_valid integer NOT NULL
);


ALTER TABLE public.req_dept_dict OWNER TO postgres;

--
-- Name: right_class; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.right_class (
    serial_no integer NOT NULL,
    class_id integer NOT NULL,
    class_name character varying(100) NOT NULL,
    is_valid integer NOT NULL,
    description character varying(200)
);


ALTER TABLE public.right_class OWNER TO postgres;

--
-- Name: right_detail; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.right_detail (
    serial_no integer NOT NULL,
    right_id integer NOT NULL,
    class_id integer NOT NULL,
    right_name character varying(100) NOT NULL,
    is_valid integer NOT NULL,
    description character varying(200)
);


ALTER TABLE public.right_detail OWNER TO postgres;

--
-- Name: right_of_role; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.right_of_role (
    role_class_id integer NOT NULL,
    right_id integer NOT NULL,
    dept_code character varying(8) NOT NULL
);


ALTER TABLE public.right_of_role OWNER TO postgres;

--
-- Name: role_class; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.role_class (
    class_id integer NOT NULL,
    class_name character varying(100) NOT NULL,
    is_valid integer NOT NULL,
    description character varying(200)
);


ALTER TABLE public.role_class OWNER TO postgres;

--
-- Name: role_class_class_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.role_class_class_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.role_class_class_id_seq OWNER TO postgres;

--
-- Name: role_class_class_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.role_class_class_id_seq OWNED BY public.role_class.class_id;


--
-- Name: role_of_user; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.role_of_user (
    user_id character varying(16) NOT NULL,
    class_id integer NOT NULL
);


ALTER TABLE public.role_of_user OWNER TO postgres;

--
-- Name: severity_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.severity_dict (
    serial_no integer NOT NULL,
    severity_code character varying(30) NOT NULL,
    severity_name character varying(30) NOT NULL
);


ALTER TABLE public.severity_dict OWNER TO postgres;

--
-- Name: sex_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.sex_dict (
    serial_no integer NOT NULL,
    sex_name character varying(15) NOT NULL,
    sex_flag character varying(1) NOT NULL
);


ALTER TABLE public.sex_dict OWNER TO postgres;

--
-- Name: upload_status_dict; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.upload_status_dict (
    serial_no integer NOT NULL,
    upload_code character varying(30) NOT NULL,
    upload_name character varying(30) NOT NULL
);


ALTER TABLE public.upload_status_dict OWNER TO postgres;

--
-- Name: users; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.users (
    user_id character varying(16) NOT NULL,
    user_pwd character varying(32) NOT NULL,
    user_name character varying(64),
    electronic_signature bytea,
    private_key character varying(1000),
    public_key character varying(300),
    user_dept character varying(8),
    user_status character varying(1) NOT NULL,
    create_date timestamp without time zone,
    datetime_stamp character varying(2000),
    usercertid character varying(500)
);


ALTER TABLE public.users OWNER TO postgres;

--
-- Name: version_info; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.version_info (
    version character varying(10) NOT NULL,
    memo character varying(100)
);


ALTER TABLE public.version_info OWNER TO postgres;

--
-- Name: view_allexamlist; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.view_allexamlist AS
SELECT exam_master.heart_rate, exam_master.p_duration, exam_master.pr_interval, exam_master.qrs_duration, exam_master.qt_interval, exam_master.qtc_interval, exam_master.p_axis, exam_master.qrs_axis, exam_master.t_axis, exam_master.regist_date_time, exam_master.req_date_time, exam_master.order_date_time, exam_master.age, exam_master.change_status AS change_status_name, exam_master.exam_item, exam_master.performed_by, exam_master.result_status, exam_disable_history.disable_date_time, exam_disable_history.user_id AS disable_user_name, exam_disable_history.reason, exam_master.fee, exam_master.currency_unit AS currency_unit_name, exam_master.doctor_advice, exam_master.priority, exam_master.priority AS priority_name, exam_master.exam_date_time, exam_master.diag_result, req_dept_dict.dept_name AS req_dept_name, exam_master.sickbed_no, exam_master.visit_id, exam_master.patient_source AS patient_source_name, exam_master.exam_id, exam_master.appoint_id, exam_master.result_status AS exam_result_status_name, exam_master.filedelivery_status AS filedelivery_name, exam_master.upload_status AS upload_name, exam_master.export_status AS export_name, exam_master.print_status AS print_name, exam_master.exam_class AS exam_class_name, exam_master.exam_item AS exam_item_name, exam_master.performed_by AS dept_name, exam_master.device_id AS device_name, user2.user_name AS technician_name, p.patient_id, p.patient_name, exam_master.req_physician, p.sex AS sex_name, exam_master.age_unit AS age_unit_name, user1.user_name AS reporter_name, exam_master.report_date_time, exam_master.severity AS severity_name, exam_master.record_guid, exam_master.custom_1, exam_master.custom_2, p.date_of_birth, exam_master.requested_procedure_id, exam_master.sps_start_time, exam_master.scheduled_station_aetitle, exam_master.scheduled_procedure_step_location, exam_master.scheduled_protocol_code_meaning, exam_master.requested_procedure_description, exam_master.scheduled_procedure_step_description, exam_master.requested_procedure_code_meaning, exam_master.scheduled_procedure_step_start_time, exam_master.scheduled_protocol_code_value, exam_master.scheduled_protocol_coding_scheme_designator, exam_master.requested_procedure_code_value, exam_master.requested_procedure_coding_scheme_designator, exam_master.scheduled_procedure_step_id, exam_master.referenced_sop_class_uid, exam_master.referenced_sop_instance_uid, exam_master.stress_project_name, exam_master.stress_total_time, exam_master.stress_exercise_total_time, exam_master.stress_resting_hr, exam_master.stress_hr_max, exam_master.stress_resting_sbp, exam_master.stress_resting_dbp, exam_master.stress_sbp_max, exam_master.stress_dbp_max, exam_master.stress_rpp_max, exam_master.stress_stop_reason, exam_master.stress_st_max, exam_master.stress_st_max_time, exam_master.stress_st_min, exam_master.stress_st_min_time, exam_master.stress_st_change, exam_master.stress_st_change_time, exam_master.stress_mets_max, exam_master.stress_duke, exam_master.stress_fai1, exam_master.stress_fai2, race_dict.race_flag AS race_name, exam_master.consultation_purpose, exam_master.chk_date_time, exam_master.diag_conclusion FROM ((((public.exam_master LEFT JOIN public.req_dept_dict ON (((req_dept_dict.dept_code)::text = (exam_master.req_dept)::text))) LEFT JOIN public.exam_disable_history ON (((exam_master.exam_id)::text = (exam_disable_history.exam_id)::text))) LEFT JOIN public.users user2 ON (((user2.user_id)::text = (exam_master.technician)::text))) LEFT JOIN public.users user1 ON (((user1.user_id)::text = (exam_master.reporter)::text))), ((public.patient_info p LEFT JOIN public.sex_dict ON (((sex_dict.sex_flag)::text = (p.sex)::text))) LEFT JOIN public.race_dict ON (((race_dict.race_flag)::text = (p.race)::text))) WHERE ((p.patient_id)::text = (exam_master.patient_id)::text);


ALTER VIEW public.view_allexamlist OWNER TO postgres;

--
-- Name: view_case_colection; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.view_case_colection AS
SELECT examrecord.date_of_birth, exam_result_status_dict.exam_result_status_code AS exam_result_status_name, examrecord.collect_time, examrecord.collecttype, examrecord.exam_id, examrecord.patient_name, sex_dict.sex_flag AS sex, examrecord.age, age_unit_dict.unit_code AS age_unit, examrecord.sickbed_no, dept_dict.dept_code AS dept_name, exam_class_dict.exam_class_code AS exam_class_name, exam_item_dict.exam_item_code AS exam_item_name, examrecord.req_dept_name, examrecord.exam_date_time, examrecord.diag_result, examrecord.clin_diag, examrecord.medicine_history, examrecord.disease_history FROM ((((((public.exam_record_collection examrecord LEFT JOIN public.exam_item_dict ON (((examrecord.exam_item)::text = (exam_item_dict.exam_item_code)::text))) LEFT JOIN public.exam_result_status_dict ON (((examrecord.result_status)::text = (exam_result_status_dict.exam_result_status_code)::text))) LEFT JOIN public.age_unit_dict ON (((examrecord.age_unit)::text = (age_unit_dict.unit_code)::text))) LEFT JOIN public.exam_class_dict ON (((examrecord.exam_class)::text = (exam_class_dict.exam_class_code)::text))) LEFT JOIN public.dept_dict ON (((examrecord.performed_by)::text = (dept_dict.dept_code)::text))) LEFT JOIN public.sex_dict ON (((examrecord.sex)::text = (sex_dict.sex_flag)::text)));


ALTER VIEW public.view_case_colection OWNER TO postgres;

--
-- Name: view_user_right; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.view_user_right AS
SELECT role_of_user.user_id, right_of_role.right_id, right_of_role.dept_code, right_detail.right_name FROM (((public.right_of_role JOIN public.role_class ON ((right_of_role.role_class_id = role_class.class_id))) JOIN public.right_detail ON ((right_of_role.right_id = right_detail.right_id))) JOIN public.role_of_user ON ((role_class.class_id = role_of_user.class_id))) WHERE (right_of_role.role_class_id IN (SELECT role_of_user_nickname.class_id FROM public.role_of_user role_of_user_nickname WHERE (role_class.is_valid = 1)));


ALTER VIEW public.view_user_right OWNER TO postgres;

--
-- Name: client_dict serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.client_dict ALTER COLUMN serial_no SET DEFAULT nextval('public.client_dict_serial_no_seq'::regclass);


--
-- Name: collection_type_dict serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.collection_type_dict ALTER COLUMN serial_no SET DEFAULT nextval('public.collection_type_dict_serial_no_seq'::regclass);


--
-- Name: consult_exam_id_of_users serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.consult_exam_id_of_users ALTER COLUMN serial_no SET DEFAULT nextval('public.consult_exam_id_of_users_serial_no_seq'::regclass);


--
-- Name: dept_level_relation serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_level_relation ALTER COLUMN serial_no SET DEFAULT nextval('public.dept_level_relation_serial_no_seq'::regclass);


--
-- Name: exam_appoints id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints ALTER COLUMN id SET DEFAULT nextval('public.exam_appoints_id_seq'::regclass);


--
-- Name: exam_collect_data serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_collect_data ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_collect_data_serial_no_seq'::regclass);


--
-- Name: exam_diagnosis_history serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_diagnosis_history ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_diagnosis_history_serial_no_seq'::regclass);


--
-- Name: exam_disable_history serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_disable_history ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_disable_history_serial_no_seq'::regclass);


--
-- Name: exam_download_history serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_download_history ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_download_history_serial_no_seq'::regclass);


--
-- Name: exam_export_history serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_export_history ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_export_history_serial_no_seq'::regclass);


--
-- Name: exam_id_serial serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_id_serial ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_id_serial_serial_no_seq'::regclass);


--
-- Name: exam_manually_match serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_manually_match ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_manually_match_serial_no_seq'::regclass);


--
-- Name: exam_master_item_data serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master_item_data ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_master_item_data_serial_no_seq'::regclass);


--
-- Name: exam_measure_history serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_measure_history ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_measure_history_serial_no_seq'::regclass);


--
-- Name: exam_patient_history serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_patient_history ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_patient_history_serial_no_seq'::regclass);


--
-- Name: exam_print_history serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_print_history ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_print_history_serial_no_seq'::regclass);


--
-- Name: exam_reading_history serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_reading_history ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_reading_history_serial_no_seq'::regclass);


--
-- Name: exam_reason_history serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_reason_history ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_reason_history_serial_no_seq'::regclass);


--
-- Name: exam_savereport_history serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_savereport_history ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_savereport_history_serial_no_seq'::regclass);


--
-- Name: exam_upload_history serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_upload_history ALTER COLUMN serial_no SET DEFAULT nextval('public.exam_upload_history_serial_no_seq'::regclass);


--
-- Name: exercise_ecg_code id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exercise_ecg_code ALTER COLUMN id SET DEFAULT nextval('public.exercise_ecg_code_id_seq'::regclass);


--
-- Name: media_dict id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.media_dict ALTER COLUMN id SET DEFAULT nextval('public.media_dict_id_seq'::regclass);


--
-- Name: message_records serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_records ALTER COLUMN serial_no SET DEFAULT nextval('public.message_records_serial_no_seq'::regclass);


--
-- Name: patient_id_serial serial_no; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.patient_id_serial ALTER COLUMN serial_no SET DEFAULT nextval('public.patient_id_serial_serial_no_seq'::regclass);


--
-- Name: role_class class_id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.role_class ALTER COLUMN class_id SET DEFAULT nextval('public.role_class_class_id_seq'::regclass);


--
-- Data for Name: added_right_of_user; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.added_right_of_user (user_id, right_id, is_allow) FROM stdin;
\.


--
-- Data for Name: age_unit_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.age_unit_dict (serial_no, unit_code, age_unit_name, is_default) FROM stdin;
1	Y	Year	1
2	M	Month	0
3	W	Week	0
4	D	Day	0
5	H	Hour	0
\.


--
-- Data for Name: body_height_unit_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.body_height_unit_dict (serial_no, unit_code, body_height_unit_name, is_default) FROM stdin;
2	inch	inch	0
1	cm	cm	1
\.


--
-- Data for Name: body_weight_unit_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.body_weight_unit_dict (serial_no, unit_code, body_weight_unit_name, is_default) FROM stdin;
2	pound	lb.	0
1	kg	kg	1
\.


--
-- Data for Name: call_status_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.call_status_dict (serial_no, call_code, call_name) FROM stdin;
1	WAITING	Waiting
2	CALLED	Called
\.


--
-- Data for Name: change_status_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.change_status_dict (serial_no, change_code, change_name) FROM stdin;
1	UNCHANGED	UNCHANGED
2	CHANGED	CHANGED
\.


--
-- Data for Name: client_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.client_dict (serial_no, client_ip, serial_number, memo) FROM stdin;
\.


--
-- Data for Name: collection_type_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.collection_type_dict (serial_no, type_name) FROM stdin;
1	Normal ECG
2	Arrhythmia
3	Conduction Block
4	Myocardial Infarction
5	Atrial  flutter/fibrillation
6	Others
\.


--
-- Data for Name: consult_exam_id_of_users; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.consult_exam_id_of_users (serial_no, exam_id, user_id) FROM stdin;
\.


--
-- Data for Name: consultation_status_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.consultation_status_dict (serial_no, consultation_code, consultation_name) FROM stdin;
1	NONCONSULT	NONCONSULT
2	CONSULTING	CONSULTING
3	CONSULTED	CONSULTED
\.


--
-- Data for Name: currency_unit_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.currency_unit_dict (serial_no, unit_code, currency_unit_name, is_default) FROM stdin;
2	USD	USD	0
3	HKD	HKD	0
4	EUR	EUR	0
1	RMB	RMB	1
\.


--
-- Data for Name: custom_title; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.custom_title (custom_title_code, custom_title_name) FROM stdin;
1	\N
2	\N
\.


--
-- Data for Name: dept_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.dept_dict (serial_no, dept_code, dept_name, phone_number, outp_or_inp, item_status, dept_level, is_valid) FROM stdin;
1	1	Outpatient ECG Dept.	\N	1	1	1	1
\.


--
-- Data for Name: dept_exam_item_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.dept_exam_item_dict (dept_code, exam_class_code, exam_item_code) FROM stdin;
\.


--
-- Data for Name: dept_level_relation; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.dept_level_relation (serial_no, current_dept_code, upper_dept_code) FROM stdin;
\.


--
-- Data for Name: dept_oi_attr_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.dept_oi_attr_dict (oi_attr_code, oi_attr_name) FROM stdin;
1	Inpatient
2	Outpatient
3	Outpatient/Inpatient
4	Others
\.


--
-- Data for Name: diagsync_status_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.diagsync_status_dict (serial_no, diagsync_code, diagsync_name) FROM stdin;
1	UNSYNCHRONIZED	UNSYNCHRONIZED
2	SYNCHRONIZED	SYNCHRONIZED
\.


--
-- Data for Name: ecg_devices_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.ecg_devices_dict (device_id, dept_code, device_name, device_modle, memo, device_ip, device_status, item_status) FROM stdin;
1	1	SE-1515	SE-1515	Default	\N	\N	1
\.


--
-- Data for Name: exam_appoints; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_appoints (id, appoint_id, performed_by, exam_class, exam_item, patient_id, patient_name, sex, date_of_birth, race, unit, mailing_address, zip_code, phone_number, age, age_unit, body_height, body_height_unit, body_weight, body_weight_unit, systolic_pressure, diastolic_pressure, pressure_unit, exam_reason, doctor_advice, clin_symp, phys_sign, relevant_lab_test, relevant_diag, patient_source, visit_id, ward_no, sickbed_no, req_date_time, req_dept_name, req_dept, req_physician, req_memo, result_status, custom_1, custom_2, medicine_history, patient_statement, disease_history, priority, fee, currency_unit) FROM stdin;
\.


--
-- Data for Name: exam_class_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_class_dict (serial_no, exam_class_code, exam_class_name, is_valid, item_status) FROM stdin;
1	1	Resting ECG	1	1
2	2	Exercise ECG	1	1
3	3	Holter ECG	1	1
\.


--
-- Data for Name: exam_class_item_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_class_item_dict (exam_class_code, exam_item_code) FROM stdin;
1	1
1	2
1	3
1	4
1	5
1	8
1	9
1	10
1	11
2	6
3	12
3	13
\.


--
-- Data for Name: exam_collect_data; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_collect_data (serial_no, exam_id, media, filepath, data_type, guid) FROM stdin;
\.


--
-- Data for Name: exam_diagnosis_history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_diagnosis_history (serial_no, exam_id, report_date_time, user_id, ca_signature, electronic_stamp, diag_result, datetime_stamp, usercertid) FROM stdin;
53	2026051500597	2026-05-15 17:40:56	ECG	\N	\N	\N	\N	\N
54	2026051500595	2026-05-15 17:41:14	ECG	\N	\N	\N	\N	\N
55	2026051500593	2026-05-15 17:42:16	ECG	\N	\N	\N	\N	\N
56	2026051500591	2026-05-15 17:42:51	ECG	\N	\N	\N	\N	\N
57	2026051500588	2026-05-15 17:43:09	ECG	\N	\N	\N	\N	\N
58	2026051500586	2026-05-15 17:43:29	ECG	\N	\N	\N	\N	\N
59	2026051500582	2026-05-15 17:44:14	ECG	\N	\N	\N	\N	\N
60	2026051500577	2026-05-15 17:44:47	ECG	\N	\N	\N	\N	\N
61	2026051500572	2026-05-15 17:45:18	ECG	\N	\N	\N	\N	\N
62	2026051500569	2026-05-15 17:45:41	ECG	\N	\N	\N	\N	\N
63	2026051500567	2026-05-15 17:45:59	ECG	\N	\N	\N	\N	\N
64	2026051500563	2026-05-15 17:46:16	ECG	\N	\N	\N	\N	\N
65	2026051500561	2026-05-15 17:46:35	ECG	\N	\N	\N	\N	\N
66	2026051500558	2026-05-15 17:46:57	ECG	\N	\N	\N	\N	\N
67	2026051500556	2026-05-15 17:47:16	ECG	\N	\N	\N	\N	\N
68	2026051500552	2026-05-15 17:47:37	ECG	\N	\N	\N	\N	\N
69	2026051500548	2026-05-15 17:48:02	ECG	\N	\N	\N	\N	\N
70	2026051500546	2026-05-15 17:48:20	ECG	\N	\N	\N	\N	\N
71	2026051500541	2026-05-15 17:48:35	ECG	\N	\N	\N	\N	\N
72	2026051500538	2026-05-15 17:48:53	ECG	\N	\N	\N	\N	\N
73	2026051500536	2026-05-15 17:49:16	ECG	\N	\N	\N	\N	\N
74	2026051500531	2026-05-15 17:49:33	ECG	\N	\N	\N	\N	\N
75	2026051500529	2026-05-15 17:49:53	ECG	\N	\N	\N	\N	\N
76	2026051500527	2026-05-15 17:54:03	ECG	\N	\N	\N	\N	\N
77	2026051500525	2026-05-15 17:54:21	ECG	\N	\N	\N	\N	\N
78	2026051500523	2026-05-15 17:54:40	ECG	\N	\N	\N	\N	\N
79	2026051500521	2026-05-15 17:55:24	ECG	\N	\N	\N	\N	\N
80	2026051500519	2026-05-15 17:55:42	ECG	\N	\N	\N	\N	\N
81	2026051500516	2026-05-15 17:56:00	ECG	\N	\N	\N	\N	\N
82	2026051500513	2026-05-15 17:56:19	ECG	\N	\N	\N	\N	\N
83	2026051500511	2026-05-15 17:56:36	ECG	\N	\N	\N	\N	\N
84	2026051500508	2026-05-15 17:56:56	ECG	\N	\N	\N	\N	\N
85	2026051500506	2026-05-15 17:57:15	ECG	\N	\N	\N	\N	\N
86	2026051500504	2026-05-15 17:57:34	ECG	\N	\N	\N	\N	\N
87	2026051500502	2026-05-15 17:57:54	ECG	\N	\N	\N	\N	\N
88	2026071500001	2026-07-15 17:58:48	ECG	\N	\N	心房起搏心律 \r\nT波倒置(II,III,aVF,V5,V6)	\N	\N
90	2026072800003	2026-07-28 15:56:48	ECG	\N	\N	非窦性心动过缓 \r\n异常Q波(V1,V2) \r\n前间壁心肌梗死	\N	\N
91	2026072800003	2026-07-28 16:08:12	ECG	\N	\N	非窦性心动过缓 \r\n短PR间期 \r\n不完全性左束支阻滞 \r\n异常Q波(V1,V2) \r\nr波递增不良(V3) \r\n前间壁心肌梗死 \r\n中度ST段压低(V4) \r\nT波改变(I,II,aVF,V4,V5,V6)	\N	\N
92	2026072800004	2026-07-28 16:19:32	ECG	\N	\N	交界性逸搏心律 \r\n异常Q波(V1,V2) \r\nr波递增不良(V3) \r\n前间壁心肌梗死 \r\n轻度ST段抬高(V2) \r\nT波倒置(I,II,aVL,V5,V6)	\N	\N
93	2026060800001	2026-08-11 15:53:10	ECG	\N	\N	窦性心律 \r\nPtfV1增大 \r\n异常q波(V1) \r\n室性期前收缩二联律 \r\n右心房肥大 \r\n显著心电轴右偏	\N	\N
\.


--
-- Data for Name: exam_disable_history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_disable_history (serial_no, exam_id, disable_date_time, user_id, reason) FROM stdin;
\.


--
-- Data for Name: exam_download_history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_download_history (serial_no, exam_id, download_date_time, user_id) FROM stdin;
\.


--
-- Data for Name: exam_export_history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_export_history (serial_no, exam_id, export_date_time, user_id, format) FROM stdin;
22	2026060300007	2026-06-03 15:05:05	ECG	FDA-XML
23	2026060300006	2026-06-03 15:06:50	ECG	FDA-XML
24	2026060300005	2026-06-03 15:08:23	ECG	FDA-XML
25	2026060300004	2026-06-03 15:08:30	ECG	FDA-XML
26	2026060300003	2026-06-03 15:08:39	ECG	FDA-XML
27	2026060300002	2026-06-03 15:08:45	ECG	FDA-XML
28	2026061100001	2026-06-11 11:49:21	ECG	FDA-XML
29	2026070800001	2026-07-08 16:33:28	ECG	FDA-XML
30	2026070800002	2026-07-08 16:33:32	ECG	FDA-XML
31	2026070800001	2026-07-08 16:34:00	ECG	SCP
32	2026070800001	2026-07-08 16:34:12	ECG	DAT
33	2026070800002	2026-07-08 16:34:22	ECG	DAT
34	2026072000004	2026-07-20 17:23:28	ECG	FDA-XML
35	2026072000003	2026-07-20 17:23:31	ECG	FDA-XML
36	2026072000001	2026-07-20 17:23:34	ECG	FDA-XML
37	2026072000002	2026-07-20 17:23:37	ECG	FDA-XML
190	2026072300153	2026-07-23 20:06:08	ECG	FDA-XML
191	2026072300154	2026-07-23 20:06:17	ECG	FDA-XML
192	2026072300154	2026-07-24 13:27:41	ECG	FDA-XML
193	2026072300153	2026-07-24 13:27:50	ECG	FDA-XML
197	2026072800003	2026-07-28 15:58:21	ECG	FDA-XML
198	2026072800004	2026-07-28 15:58:28	ECG	FDA-XML
199	2026072600014	2026-08-05 18:12:33	ECG	FDA-XML
200	2026081200001	2026-08-12 10:33:15	ECG	FDA-XML
201	2026081200002	2026-08-12 10:33:40	ECG	FDA-XML
\.


--
-- Data for Name: exam_id_serial; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_id_serial (serial_no, date, queue_serial_number) FROM stdin;
1	2025-09-08 00:00:00	2
2	2025-09-09 00:00:00	4
41	2026-07-28 00:00:00	5
3	2025-09-22 00:00:00	5
27	2026-05-15 00:00:00	603
28	2026-05-28 00:00:00	2
4	2025-09-23 00:00:00	6
5	2025-09-26 00:00:00	3
6	2025-09-28 00:00:00	2
42	2026-08-12 00:00:00	2
7	2025-10-14 00:00:00	3
43	2026-08-17 00:00:00	1
8	2025-10-20 00:00:00	4
29	2026-06-03 00:00:00	7
9	2025-11-11 00:00:00	7
30	2026-06-08 00:00:00	3
31	2026-06-10 00:00:00	1
10	2025-11-24 00:00:00	4
11	2025-12-02 00:00:00	3
12	2025-12-03 00:00:00	1
13	2025-12-16 00:00:00	3
32	2026-06-11 00:00:00	4
14	2025-12-17 00:00:00	4
15	2025-12-19 00:00:00	1
16	2025-12-23 00:00:00	3
17	2026-01-12 00:00:00	1
33	2026-06-15 00:00:00	3
18	2026-01-20 00:00:00	4
19	2026-01-30 00:00:00	1
20	2026-02-03 00:00:00	1
21	2026-02-08 00:00:00	1
22	2026-02-10 00:00:00	1
23	2026-03-04 00:00:00	2
24	2026-03-09 00:00:00	1
25	2026-04-07 00:00:00	1
26	2026-05-13 00:00:00	1
34	2026-06-18 00:00:00	3
35	2026-07-08 00:00:00	2
36	2026-07-14 00:00:00	2
37	2026-07-15 00:00:00	4
38	2026-07-20 00:00:00	4
39	2026-07-23 00:00:00	154
40	2026-07-26 00:00:00	14
\.


--
-- Data for Name: exam_item_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_item_dict (serial_no, exam_item_code, exam_item_name, is_valid, item_status, exam_item_fee, currency_unit) FROM stdin;
1	8	9-lead Resting ECG	1	1	\N	RMB
2	1	12-lead Resting ECG	1	1	\N	RMB
3	2	15-lead Resting ECG	1	1	\N	RMB
4	9	16-lead Resting ECG	1	1	\N	RMB
5	11	18-lead Resting ECG	1	1	\N	RMB
6	3	Rhythm ECG	1	1	\N	RMB
7	4	HRV	1	1	\N	RMB
8	5	VCG	1	1	\N	RMB
9	10	Pharmacological Study	1	1	\N	RMB
10	6	Exercise ECG	1	1	\N	RMB
11	12	3-lead Holter ECG	1	1	\N	RMB
12	13	12-lead Holter ECG	1	1	\N	RMB
\.


--
-- Data for Name: exam_manually_match; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_manually_match (serial_no, appoint_id, exam_id, performed_by, exam_class, exam_item, patient_id, name, sex, date_of_birth, age, age_unit, visit_id, device_id, exam_date_time, cause, guid, result_status) FROM stdin;
\.


--
-- Data for Name: exam_master; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_master (appoint_id, exam_id, performed_by, exam_class, exam_item, patient_id, unit, mailing_address, zip_code, phone_number, age, age_unit, body_height, body_height_unit, body_weight, body_weight_unit, systolic_pressure, diastolic_pressure, pressure_unit, exam_reason, doctor_advice, clin_symp, phys_sign, relevant_lab_test, relevant_diag, patient_source, visit_id, ward_no, sickbed_no, req_date_time, req_dept_name, req_dept, req_physician, req_memo, device_id, exam_date_time, technician, report_date_time, reporter, clin_diag, result_status, custom_1, custom_2, medicine_history, patient_statement, disease_history, regist_user_id, regist_date_time, order_date_time, severity, pacemake, print_status, reason_statements, diag_result, queue_serial_number, call_status, consultation_status, upload_status, export_status, change_status, filechange_status, diagsync_status, filedelivery_status, heart_rate, p_duration, pr_interval, qrs_duration, qt_interval, qtc_interval, p_axis, qrs_axis, t_axis, sv1, sv2, rv5, rv6, file_guid, record_guid, priority, fee, currency_unit, consultation_purpose, req_consultation_physician, req_consultation_date_time, match_style, match_upload_datetime, public_key, digital_signature, ca_signature, datetime_stamp, usercertid, electronic_stamp, chk_date_time, diag_conclusion, requested_procedure_id, sps_start_time, scheduled_station_aetitle, scheduled_procedure_step_location, scheduled_protocol_code_meaning, requested_procedure_description, scheduled_procedure_step_description, requested_procedure_code_meaning, scheduled_procedure_step_start_time, scheduled_protocol_code_value, scheduled_protocol_coding_scheme_designator, requested_procedure_code_value, requested_procedure_coding_scheme_designator, scheduled_procedure_step_id, referenced_sop_class_uid, referenced_sop_instance_uid, stress_project_name, stress_total_time, stress_exercise_total_time, stress_resting_hr, stress_hr_max, stress_resting_sbp, stress_resting_dbp, stress_sbp_max, stress_dbp_max, stress_rpp_max, stress_stop_reason, stress_st_max, stress_st_max_time, stress_st_min, stress_st_min_time, stress_st_change, stress_st_change_time, stress_mets_max, stress_duke, stress_fai1, stress_fai2) FROM stdin;
\N	200012300001	1	1	8	DEMOTest	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	UNPRINTED	\N	\N	\N	WAITING	NONCONSULT	UNUPLOADED	UNEXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	bcef0b62-67f2-4574-bf36-fbf926fd9241	\N	\N	\N	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	200012300002	1	1	1	DEMOTest	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	UNPRINTED	\N	\N	\N	WAITING	NONCONSULT	UNUPLOADED	UNEXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	bcef0b62-67f2-4574-bf36-fbf926fd9242	\N	\N	\N	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	200012300003	1	1	2	DEMOTest	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	UNPRINTED	\N	\N	\N	WAITING	NONCONSULT	UNUPLOADED	UNEXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	bcef0b62-67f2-4574-bf36-fbf926fd9243	\N	\N	\N	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	200012300004	1	1	9	DEMOTest	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	UNPRINTED	\N	\N	\N	WAITING	NONCONSULT	UNUPLOADED	UNEXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	bcef0b62-67f2-4574-bf36-fbf926fd9244	\N	\N	\N	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	200012300005	1	2	6	DEMOTest	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	UNPRINTED	\N	\N	\N	WAITING	NONCONSULT	UNUPLOADED	UNEXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	bcef0b62-67f2-4574-bf36-fbf926fd9245	\N	\N	\N	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	200012300006	1	1	3	DEMOTest	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	UNPRINTED	\N	\N	\N	WAITING	NONCONSULT	UNUPLOADED	UNEXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	bcef0b62-67f2-4574-bf36-fbf926fd9246	\N	\N	\N	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	200012300007	1	3	12	DEMOTest	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	UNPRINTED	\N	\N	\N	WAITING	NONCONSULT	UNUPLOADED	UNEXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	bcef0b62-67f2-4574-bf36-fbf926fd9247	\N	\N	\N	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025090800001	1	1	1	202509080001	\N	\N	\N	\N	25	Y	170	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-09-08 10:34:30	2025-09-08 10:34:30	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	26efa0da-8a68-4838-b446-5882d291cd69	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025090800002	1	1	1	202509080002	\N	\N	\N	\N	25	Y	170	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-09-08 10:36:15	2025-09-08 10:36:15	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	d68ed7ed-5576-4a6f-be8a-a79a00509fad	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025090900001	1	1	1	202509090000	\N	\N	\N	\N	\N	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-09-09 10:43:59	2025-09-09 10:43:59	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	fbd36123-a610-4bfc-8be2-799fde4f1065	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025090900002	1	2	6	202509090001	\N	\N	\N	\N	25	Y	178	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-09-09 10:44:37	2025-09-09 10:44:37	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	6d169732-2a7d-4470-bec9-bce51bab0c4f	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500494	1	1	1	202512090002	\N	\N	\N	\N	\N	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2025-12-09 18:41:27	\N	2025-12-09 18:41:44	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:19:50	2026-05-15 17:19:50	UNKNOWN	0	\N	\N	导联脱落(I,II,III,aVR,aVL,aVF,V1,V2,V3,V4,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	0	0	0	0	0	0	0	0	0	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1930506741176260729426503778774235259895	08df521f-04e5-413d-b85b-19b95d88d158	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
123456	2026051500495	1	1	1	202601210000	\N	\N	\N	\N	21	Y	168	cm	52	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	123456	\N	测试	\N	\N	6	\N	\N	1	2026-01-21 11:22:57	\N	2026-01-30 11:01:06	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:19:55	2026-05-15 17:19:55	POSTIVEDUBIOUS	0	\N	\N	窦性心动过速 \r\nT波低平(II,III,aVF,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	106	97	151	74	311	415	83	89	25	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2966906395254451991430266471161295019069	58e37ca6-e8a2-436c-b28d-10805366e1f5	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
123456	2026051500496	1	2	6	202601210000	\N	\N	\N	\N	21	Y	168	cm	52	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	123456	\N	123456	\N	\N	6	\N	\N	1	2026-01-21 11:40:28	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-05-15 17:19:59	2026-05-15 17:19:59	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	117	111	138	103	314	440	91	91	-29	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2460466612424373861423630618851261605590	204cff01-e62f-4092-acad-a029ab1fa2cf	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500497	1	2	6	202601210004	\N	\N	\N	\N	22	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-01-21 12:47:35	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-05-15 17:20:11	2026-05-15 17:20:11	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2566458594355003832123355929442992224146	a12ced15-b13a-435f-92d5-2535cf095b76	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025092200005	1	2	6	202509220001	\N	\N	\N	\N	3	M	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-09-22 16:55:48	2025-09-22 16:55:48	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	76dcc590-2c4b-4068-8ba2-65db4d846242	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500498	1	2	6	202601210000	\N	\N	\N	\N	21	Y	168	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-01-21 13:03:19	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-05-15 17:20:21	2026-05-15 17:20:21	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3233271116212522024331132984734169769064	d905146d-b781-4560-bd53-4b3be1a45034	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500499	1	1	1	202602020000	\N	\N	\N	\N	21	Y	169	cm	53	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-02 16:23:43	\N	2026-02-02 16:29:02	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:20:25	2026-05-15 17:20:25	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	86	99	162	81	331	398	71	84	65	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3980352544417118693028670537323148350088	7133a609-53ee-4269-990c-69f3a69685ee	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500500	1	2	6	202602020000	\N	\N	\N	\N	21	Y	169	cm	53	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-02 16:35:02	\N	2026-02-02 16:48:11	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-05-15 17:20:35	2026-05-15 17:20:35	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1079219251111758904521797332524236829191	ad2eae18-2ab0-4b0c-9500-085325c4bdce	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
122345	2026051500501	1	1	1	202602030001	\N	\N	\N	\N	70	Y	160	cm	54	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	12345	\N	12345	\N	\N	6	\N	\N	1	2026-02-03 10:50:08	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-05-15 17:20:40	2026-05-15 17:20:40	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	79	102	135	76	372	428	76	74	59	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2882556982133012131129984736681795072586	59016e52-f36c-4a03-86e4-3c8b300e1a1e	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500503	1	1	1	202602030002	\N	\N	\N	\N	53	Y	170	cm	73	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-03 11:22:28	\N	2026-02-03 11:27:39	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:20:54	2026-05-15 17:20:54	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\nV1呈QS型	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	82	94	160	88	364	426	59	24	58	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1919642795365745098225285866151070240643	3feef439-05db-404e-aa0d-df966b5bdd23	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500505	1	1	1	202602110000	\N	\N	\N	\N	63	Y	170	cm	84	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01163872	\N	04	\N	\N	6	\N	\N	1	2026-02-11 10:16:01	\N	2026-02-11 16:32:09	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:21:08	2026-05-15 17:21:08	POSTIVE	0	\N	\N	窦性心律 \r\nT波改变(II,III,aVF,V3,V4,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	72	90	148	85	406	447	62	87	-72	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1234370920327085520225299106172570376610	2bda0078-f3dd-4309-bd12-90e1f4de7027	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072800005	1	1	1	202607280003	\N	\N	\N	\N	32	Y	170	cm	50	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2026-07-28 16:19:53	2026-07-28 16:19:53	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	2a9cbf3e-a3e5-44f7-81e4-18ca7bf86a2c	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500502	1	2	6	202602030001	\N	\N	\N	\N	70	Y	160	cm	54	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-03 11:02:42	\N	2026-05-15 17:57:54	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:20:50	2026-05-15 17:20:50	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1379651749231855087625842211652073218737	be61288d-ff28-4471-95f1-8ce1c91894be	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	744	381	83	128	153	104	153	104	13483	达到目标心率	0.2100	1	-0.5100	2	0.1200	1	2.5000	1	-0.0984	-0.3029
\N	2025092600001	1	2	6	202509260000	\N	\N	\N	\N	25	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-09-26 10:36:48	2025-09-26 10:36:48	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	e31b5c2b-bb01-4774-a9bb-51b7c5cabbd8	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025092600002	1	2	6	202509260001	\N	\N	\N	\N	15	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-09-26 14:24:32	2025-09-26 14:24:32	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	7c0495e1-0448-40db-977d-8e58ba45deca	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025092600003	1	2	6	202509260002	\N	\N	\N	\N	3	W	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-09-26 14:43:43	2025-09-26 14:43:43	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	6189e827-fe3f-4eb0-951f-06ddc76e09b1	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500507	1	1	1	202602250000	\N	\N	\N	\N	63	Y	165	cm	52	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01165145	\N	53	\N	\N	7	\N	\N	1	2026-02-25 10:11:18	\N	2026-02-25 10:17:04	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:21:22	2026-05-15 17:21:22	POSTIVE	0	\N	\N	窦性心律 \r\n二度房室传导阻滞(2:1传导) \r\n异常q波(V1) \r\nr波递增不良(V2) \r\nT波改变(II,III,aVF,V3,V4,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	56	104	185	94	444	430	75	88	-35	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2555407951120245812927626414323572076457	a2653811-5e03-41bc-92c5-c038a2efcb53	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025101400001	1	2	6	202510140001	\N	\N	\N	\N	5	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-10-14 09:31:47	2025-10-14 09:31:47	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	b603c9f1-c985-49a1-95c3-361a32471921	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025101400002	1	1	1	202510140002	\N	\N	\N	\N	5	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-10-14 09:32:52	2025-10-14 09:32:52	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	9531a7db-f35d-4b3a-9a2f-08baebd9661a	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025101400003	1	1	1	202510140003	\N	\N	\N	\N	6	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-10-14 09:35:28	2025-10-14 09:35:28	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	59d630a5-2395-4e3f-8ec1-8b3b4e9a4177	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500509	1	1	1	202602250001	\N	\N	\N	\N	62	Y	170	cm	71	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01165218	\N	27	\N	\N	7	\N	\N	1	2026-02-25 10:53:30	\N	2026-02-25 10:58:50	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:21:36	2026-05-15 17:21:36	POSTIVE	0	\N	\N	窦性心动过缓 \r\nV1呈QS型 \r\n心电轴左偏	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	58	99	151	101	398	392	60	-37	69	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2046387604357802089427223041181126827213	5548e286-b032-4551-b8aa-e0a41d88ddbe	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500510	1	1	1	202602250002	\N	\N	\N	\N	55	Y	175	cm	73	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01155139	\N	35	\N	\N	7	\N	\N	1	2026-02-25 11:24:44	\N	2026-02-25 11:30:01	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:21:40	2026-05-15 17:21:40	POSTIVE	0	\N	\N	窦性心动过缓伴不齐 \r\n左前分支阻滞	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	56	87	147	90	430	417	73	-53	55	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2374508522248927221930322358842146169704	f4378d93-a26f-4c9c-a9e7-73cb38da4213	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500512	1	1	1	202602250003	\N	\N	\N	\N	58	Y	168	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01165570	\N	24	\N	\N	6	\N	\N	1	2026-02-25 15:34:54	\N	2026-02-25 15:40:41	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:21:54	2026-05-15 17:21:54	POSTIVE	0	\N	\N	窦性心律 \r\n轻度ST段压低(III) \r\nT波倒置(II,III,aVF,V4,V5,V6) \r\n心电轴左偏	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	63	100	168	93	411	423	57	-41	-63	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2146102801349800378029089238074175106317	5d712dcc-13ca-44f6-9bac-78892a9aa6a6	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500514	1	1	1	202602260000	\N	\N	\N	\N	79	Y	171	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01034720	\N	20	\N	\N	6	\N	\N	1	2026-02-26 09:26:23	\N	2026-02-26 09:31:35	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:22:08	2026-05-15 17:22:08	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	66	113	159	92	413	435	78	67	75	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1514870154363123791328990351813625306820	e2834229-d62d-4adf-a8c2-8f5ec0724806	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500515	1	1	1	202602270000	\N	\N	\N	\N	57	Y	170	cm	80	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01166080	\N	53	\N	\N	6	\N	\N	1	2026-02-27 09:57:46	\N	2026-02-27 10:03:05	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:22:12	2026-05-15 17:22:12	POSTIVE	0	\N	\N	窦性心律 \r\n异常Q波(V1) \r\n左心室高电压	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	71	117	172	105	394	431	65	36	58	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1700668226169497771821794506371740890025	2b3a1449-1b3b-4fca-abbf-0fe66d3458d1	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500517	1	1	1	202602270001	\N	\N	\N	\N	61	Y	168	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01166215	\N	18	\N	\N	6	\N	\N	1	2026-02-27 10:47:44	\N	2026-02-27 10:53:10	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:22:26	2026-05-15 17:22:26	POSTIVE	0	\N	\N	窦性心律 \r\n一度房室传导阻滞 \r\nT波低平(V4,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	76	107	217	96	386	434	69	88	84	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2837301684314732004031723587951046829240	cb3b3f41-1b52-435f-827f-805003488374	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500518	1	1	1	202602270002	\N	\N	\N	\N	56	Y	163	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01166210	\N	18	\N	\N	6	\N	\N	1	2026-02-27 11:06:32	\N	2026-02-27 11:36:29	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:22:30	2026-05-15 17:22:30	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\nP波增宽 \r\nV1呈QS型	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	94	126	208	95	365	457	71	57	59	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1922991397223827059625584035503121700982	490baab7-55f4-4dbf-a45c-a021dba49909	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072300153	1	1	1	202607210005	\N	\N	\N	\N	24	Y	173	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-21 13:23:38	\N	2026-07-21 16:05:48	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-23 20:05:15	2026-07-23 20:05:15	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	60	82	149	101	400	401	69	76	61	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3086968380356124633224285885641828981406	e60852f0-cc8b-4f0b-8eec-832a4beb96eb	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025111100004	1	1	1	202511110001	\N	\N	\N	\N	43	Y	175	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-11-11 14:47:11	2025-11-11 14:47:11	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	53017ce7-5251-4261-abc2-1c83e36541e1	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025111100005	1	1	1	202511110002	\N	\N	\N	\N	45	Y	178	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-11-11 14:48:42	2025-11-11 14:48:42	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	ae0c806d-7ab5-495a-b6bb-234d28913d79	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500520	1	1	1	202602270006	\N	\N	\N	\N	45	Y	162	cm	62	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-27 12:53:36	\N	2026-02-27 12:58:49	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:22:44	2026-05-15 17:22:44	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\nV1呈QS型	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	84	95	146	76	373	441	65	86	65	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1416226635166778031622188354021039827726	eea69f11-894b-4168-bcd1-7f660e985f6a	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500513	1	2	6	202602250003	\N	\N	\N	\N	58	Y	168	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01165570	\N	24	\N	\N	6	\N	\N	1	2026-02-25 15:48:21	\N	2026-05-15 17:56:19	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:22:04	2026-05-15 17:22:04	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2849199780347847368621914139612236682384	dadf4c5d-157b-457d-aba8-f0f8704541df	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	723	361	70	94	137	86	137	86	10549	综合原因终止	0.2300	2	-0.2300	1	0.1000	2	2.5000	1	0.2955	0.2468
\N	2026051500511	1	2	6	202602250002	\N	\N	\N	\N	55	Y	170	cm	73	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	00165139	\N	35	\N	\N	7	\N	\N	1	2026-02-25 11:44:25	\N	2026-05-15 17:56:36	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:21:50	2026-05-15 17:21:50	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3696939913415467265322640908543403628413	fa20a483-9775-4c1e-9695-d6cc1321e5ea	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(40-90)	724	361	56	85	122	85	134	86	9246	综合原因终止	0.2300	2	-0.2300	0	0.0600	1	3.5000	6	0.3314	0.2769
\N	2025111100006	1	2	6	202511110003	\N	\N	\N	\N	45	Y	178	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-11-11 15:38:13	2025-11-11 15:38:13	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	6968537f-16e8-428c-8f06-d41c48792729	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025111100007	1	2	6	202511110004	\N	\N	\N	\N	45	Y	175	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-11-11 15:41:10	2025-11-11 15:41:10	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	40e5ad13-0cdb-44d6-88aa-3d35cb4c2944	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025121600001	1	1	1	202512160001	\N	\N	\N	\N	22	Y	170	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-12-16 14:17:25	2025-12-16 14:17:25	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	5fbbd516-a7d5-4ea8-8cf8-328598b783d6	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025121600002	1	1	1	202512160002	\N	\N	\N	\N	22	Y	170	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-12-16 14:17:55	2025-12-16 14:17:55	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	e9f88ca7-9757-4115-8686-afe59d2b80d4	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025121600003	1	1	1	202512160003	\N	\N	\N	\N	22	Y	170	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-12-16 14:19:06	2025-12-16 14:19:06	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	0a6a542f-3744-422d-847f-1a26fcc1e913	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500522	1	1	1	202602270007	\N	\N	\N	\N	56	Y	153	cm	55	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-27 13:22:16	\N	2026-02-27 13:27:30	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:22:59	2026-05-15 17:22:59	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	66	107	155	87	423	446	64	81	52	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1848854811181967581631116119284293637998	dbf33614-26a0-4323-9b55-a6d3994a38a8	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500524	1	1	1	202602280000	\N	\N	\N	\N	52	Y	160	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-28 14:12:09	\N	2026-02-28 15:13:36	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:23:12	2026-05-15 17:23:12	NORMAL	0	\N	\N	窦性心律不齐	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	75	108	165	83	379	425	54	72	62	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1188722494170983878030947658432548550059	3e0d0c6f-97aa-4e99-923f-ad9140c1e595	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500526	1	1	1	202602280001	\N	\N	\N	\N	54	Y	175	cm	88	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-28 14:41:46	\N	2026-02-28 14:47:09	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:23:27	2026-05-15 17:23:27	POSTIVE	0	\N	\N	窦性心律 \r\nP波增宽 \r\n异常Q波(V1) \r\n左心室高电压 \r\nT波低平(V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	78	127	191	98	352	402	73	83	51	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1875202970240296139924386675043196522191	2d038874-8291-4348-98f0-673595537ba4	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025122300002	1	2	6	202512230001	\N	\N	\N	\N	22	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-12-23 16:28:48	2025-12-23 16:28:48	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	97a21831-5dc9-485c-8e7a-86a30c3bec7c	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2025122300003	1	2	6	202512230002	\N	\N	\N	\N	22	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2025-12-23 17:19:44	2025-12-23 17:19:44	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	31fb5b88-a968-4ac9-ac0f-dce8b4d042a1	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500528	1	1	1	202603010000	\N	\N	\N	\N	54	Y	170	cm	88	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-01 09:44:08	\N	2026-03-01 09:49:31	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:23:41	2026-05-15 17:23:41	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\nV1呈QS型 \r\nT波低平(V6) \r\n心电轴右偏	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	89	105	155	95	354	432	71	100	23	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1179626857109709018728263513442908623531	c908996a-b482-463d-8305-2afac8c14b23	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500530	1	1	1	202603050002	\N	\N	\N	\N	47	Y	170	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-05 09:54:59	\N	2026-03-05 10:00:18	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:23:55	2026-05-15 17:23:55	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\nV1呈QS型 \r\n心电轴右偏	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	67	107	180	112	419	443	80	100	76	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1505071776338187242825386764912818660762	8bacc879-a4db-4128-b5c9-df0d67b70dd1	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500532	1	1	1	202603060001	\N	\N	\N	\N	52	Y	170	cm	55	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01167034	\N	54	\N	\N	6	\N	\N	1	2026-03-06 09:55:30	\N	2026-03-06 10:00:53	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:24:09	2026-05-15 17:24:09	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	66	111	194	80	401	421	84	51	73	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1114205394179274344824211818561150522030	2bdc1bad-a353-4a85-8121-909440673a95	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500001	1	2	6	202605150000	\N	\N	\N	\N	23	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2026-05-15 10:20:31	2026-05-15 10:20:31	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	c0ae6c35-ffbb-456c-ac85-ffa157fee23b	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500533	1	1	1	202603090001	\N	\N	\N	\N	82	Y	155	cm	43	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01017848	\N	27	\N	\N	6	\N	\N	1	2026-03-09 09:48:17	\N	2026-03-09 09:53:37	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:24:14	2026-05-15 17:24:14	POSTIVEDUBIOUS	0	\N	\N	窦性心动过缓 \r\nT波低平(V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	58	102	146	82	459	453	67	47	48	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2103820435274623918121806937263435647901	b1fd7351-98bc-438e-b32a-acf1008df33d	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500534	1	1	1	202603090002	\N	\N	\N	\N	79	Y	168	cm	71	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01167269	\N	27	\N	\N	7	\N	\N	1	2026-03-09 10:00:44	\N	2026-03-09 10:06:44	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:24:17	2026-05-15 17:24:17	POSTIVE	0	\N	\N	显著非窦性心动过缓 \r\n二度I型房室传导阻滞	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	36	103	319	93	481	374	248	-20	18	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3120160476236160891621478974321492176228	fef1f815-c511-4a7f-bd80-c3a3ea6d1588	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500535	1	1	1	202603090003	\N	\N	\N	\N	49	Y	180	cm	85	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01072905	\N	09	\N	\N	6	\N	\N	1	2026-03-09 10:20:22	\N	2026-03-09 10:25:35	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:24:22	2026-05-15 17:24:22	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	84	119	180	87	349	413	63	27	49	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1938273294206971018925753206522104414371	a0636728-5837-46b0-a677-f9063de0bd0e	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500537	1	1	1	202603100000	\N	\N	\N	\N	41	Y	164	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01168108	\N	11	\N	\N	6	\N	\N	1	2026-03-10 09:47:43	\N	2026-03-10 09:52:52	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:24:36	2026-05-15 17:24:36	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	85	92	159	82	382	455	83	82	54	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1659236611291427376027821335421396607046	0dbefc0a-bbf6-477d-85fb-81060001f06e	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500531	1	2	6	202603050002	\N	\N	\N	\N	47	Y	170	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-05 10:03:08	\N	2026-05-15 17:49:33	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:24:05	2026-05-15 17:24:05	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3194023707132258535031100151121887959399	16df6198-5db4-4357-ae6d-f56dfb29ceb4	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(40-90)	737	369	80	107	109	75	142	85	15194	综合原因终止	0.2500	1	-0.4200	1	0.1600	1	4.9000	1	0.4004	0.3346
\N	2026051500529	1	2	6	202603010000	\N	\N	\N	\N	54	Y	170	cm	88	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-01 09:54:48	\N	2026-05-15 17:49:53	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:23:51	2026-05-15 17:23:51	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1690764626268181858429775844342239323318	f6e75f2e-f3b1-4e3c-8ddf-77d34cd9b9a6	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(50-100)	761	388	98	140	106	79	119	79	14518	综合原因终止	0.2400	1	-0.7700	1	0.1300	1	3.5000	1	0.3013	0.2417
\N	2026020800001	1	1	1	202602080001	\N	\N	\N	\N	\N	Y	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2026-02-08 11:02:19	2026-02-08 11:02:19	\N	\N	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	4070f239-7b73-4a08-83dc-1d814adcaa15	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500527	1	2	6	202602280001	\N	\N	\N	\N	54	Y	175	cm	88	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-28 14:51:48	\N	2026-05-15 17:54:03	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:23:37	2026-05-15 17:23:37	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3214534475394705652828527010542089256398	f13c97a9-0e15-466f-a60a-37c6ca1cecb8	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(50-100)	748	362	86	144	118	93	188	105	26884	达到目标心率	1.6000	1	-0.3300	1	1.4800	1	4.7000	-64	0.3410	0.2848
\N	2026051500523	1	2	6	202602270007	\N	\N	\N	\N	56	Y	153	cm	55	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-27 13:31:10	\N	2026-05-15 17:54:40	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:23:09	2026-05-15 17:23:09	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2772596125354938414422963805761903267198	ce34da46-1932-48d5-9924-d292a8f5d8ea	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	750	387	65	141	128	84	149	84	17920	达到目标心率	0.2200	0	-0.2400	1	0.1000	1	3.0000	1	0.0977	-0.0336
\N	2026051500521	1	2	6	202602270006	\N	\N	\N	\N	45	Y	162	cm	62	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-27 13:01:58	\N	2026-05-15 17:55:24	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:22:55	2026-05-15 17:22:55	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3061201826172826918723144620933352215780	74746a84-6edf-4e2f-aca7-086df4c71866	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	799	408	90	151	110	76	110	76	16390	综合原因终止	0.1900	2	-0.2700	1	0.1500	2	4.3000	1	0.1746	0.0721
\N	2026061800001	1	2	6	202606180000	\N	\N	\N	\N	22	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2026-06-18 10:06:38	2026-06-18 10:06:38	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	c279a2ec-070b-4bbe-8c90-7410efc6b816	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051300001	1	1	1	202605130001	\N	\N	\N	\N	\N	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2026-05-13 17:49:34	2026-05-13 17:49:34	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	662f84a9-a795-4aa1-83b8-14eedee934d5	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500539	1	1	1	202603100001	\N	\N	\N	\N	54	Y	160	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01168025	\N	42	\N	\N	6	\N	\N	1	2026-03-10 10:30:45	\N	2026-03-10 10:35:52	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:24:49	2026-05-15 17:24:49	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	64	89	130	88	402	418	56	82	11	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2872573422119690201124336675864179320672	4eff4013-f369-433d-a68f-c4306a2ecdea	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500540	1	1	1	202603110001	\N	\N	\N	\N	52	Y	163	cm	69	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01167975	\N	35	\N	\N	6	\N	\N	1	2026-03-11 10:53:35	\N	2026-03-11 10:58:43	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:24:53	2026-05-15 17:24:53	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	69	95	178	99	386	414	16	41	41	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2424271828202344346528734410051548226363	7d0f6f77-a5bc-4232-a230-5d626ceab5a9	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500542	1	1	1	202603130000	\N	\N	\N	\N	59	Y	150	cm	56	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01168524	\N	05	\N	\N	6	\N	\N	1	2026-03-13 09:43:45	\N	2026-03-13 09:49:02	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:25:07	2026-05-15 17:25:07	POSTIVE	0	\N	\N	窦性心律 \r\n异常q波(V1) \r\nT波倒置(II,III,aVF,V3,V4,V5,V6) \r\n心电轴右偏	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	80	101	150	80	370	428	75	96	-58	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2567100625230190663328696386352904929630	1956a614-d586-4385-83ef-64e2e587aada	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500543	1	1	1	202603130001	\N	\N	\N	\N	60	Y	168	cm	74	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01026640	\N	42	\N	\N	6	\N	\N	1	2026-03-13 09:56:45	\N	2026-03-13 10:01:59	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:25:11	2026-05-15 17:25:11	POSTIVE	0	\N	\N	窦性心律 \r\n异常q波(V1) \r\nT波低平(V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	67	110	172	82	356	376	61	63	44	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2460754222357880819825371242861266669821	d657fece-6c14-4aa0-9782-b5472b075057	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500544	1	1	1	202603130002	\N	\N	\N	\N	80	Y	168	cm	60	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01168349	\N	04	\N	\N	6	\N	\N	1	2026-03-13 10:10:56	\N	2026-03-13 10:16:07	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:25:15	2026-05-15 17:25:15	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\n心电轴右偏	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	81	110	198	86	364	423	64	95	59	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.4107664732124492673027062346183566371405	26f684ad-cedf-4547-800c-54082e92ac04	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500545	1	1	1	202603160000	\N	\N	\N	\N	64	Y	170	cm	66	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01161396	\N	53	\N	\N	6	\N	\N	1	2026-03-16 09:46:23	\N	2026-03-16 09:51:41	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:25:19	2026-05-15 17:25:19	POSTIVE	0	\N	\N	窦性心律 \r\n异常Q波(V1,V2) \r\n前间壁心肌梗死 \r\n左心室高电压 \r\nT波低平(II,III,aVF,V4,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	82	119	152	93	360	422	65	70	26	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3582775693308269963027229702931430175730	7f562b27-693e-4c98-af44-b6786c58ca56	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500547	1	1	1	202603180000	\N	\N	\N	\N	75	Y	159	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01163222	\N	9	\N	\N	7	\N	\N	1	2026-03-18 10:11:04	\N	2026-03-18 10:17:42	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:25:33	2026-05-15 17:25:33	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\nT波低平(V3,V4)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	78	112	177	88	397	454	17	38	39	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2752022101385792417528643443481406870457	98a3ee58-8efd-4d5e-9407-7baaf43d2602	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500549	1	1	1	202603180001	\N	\N	\N	\N	64	Y	158	cm	46	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01169367	\N	18	\N	\N	7	\N	\N	1	2026-03-18 10:49:44	\N	2026-03-18 10:54:52	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:25:47	2026-05-15 17:25:47	POSTIVE	0	\N	\N	窦性心律 \r\nV1呈QS型 \r\n中度ST段压低(V2,V3) \r\nT波改变(I,II,III,aVL,aVF,V1,V2,V3,V4,V5)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	80	96	158	106	412	476	76	70	187	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2471119199232130416923086536511718881819	948a52fe-0d5e-43e3-8e00-4c859d872770	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500550	1	1	1	202603180002	\N	\N	\N	\N	68	Y	172	cm	71	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01169368	\N	22	\N	\N	7	\N	\N	1	2026-03-18 11:08:50	\N	2026-03-18 11:14:00	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:25:51	2026-05-15 17:25:51	POSTIVE	0	\N	\N	窦性心律 \r\nV1呈QS型 \r\nT波改变(II,III,aVF,V4,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	61	109	165	83	378	382	74	87	-20	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1152606410127908580522674418663527600171	ac570ab2-f408-49c5-984c-7e9c5fc6ff7f	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500551	1	1	1	202603230000	\N	\N	\N	\N	55	Y	173	cm	90	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01169829	\N	46	\N	\N	6	\N	\N	1	2026-03-23 09:43:16	\N	2026-03-23 09:48:24	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:25:54	2026-05-15 17:25:54	POSTIVE	0	\N	\N	窦性心动过缓 \r\nT波改变(I,II,III,aVF,V4,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	58	119	182	89	401	396	64	41	-62	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1946119838417918460922254075263342925028	2cbf14bf-ff16-4eca-8218-4079cb6ded2e	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500553	1	1	1	202603230001	\N	\N	\N	\N	54	Y	171	cm	73	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01169502	\N	42	\N	\N	7	\N	\N	1	2026-03-23 10:15:02	\N	2026-03-23 10:20:19	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:26:08	2026-05-15 17:26:08	POSTIVE	0	\N	\N	窦性心动过缓 \r\n怀疑肥厚性心肌病 \r\n左心室肥厚 \r\n可能继发性ST-T改变	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	50	105	149	123	484	445	73	36	203	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3053713280374657943731068222102360250337	3aabdfec-a6b6-4718-9f0d-b107a20c92b0	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500554	1	1	1	202603230001	\N	\N	\N	\N	54	Y	171	cm	73	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01169502	\N	42	\N	\N	7	\N	\N	1	2026-03-23 10:23:12	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-05-15 17:26:12	2026-05-15 17:26:12	POSTIVE	0	\N	\N	窦性心动过缓 \r\nP波增宽 \r\n怀疑肥厚性心肌病 \r\n左心室肥厚 \r\n可能继发性ST-T改变	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	52	121	149	122	482	451	74	35	217	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1759088011290300271923751315813472837247	3e60c8c4-4c0a-4772-95e5-a92a24d950e6	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500555	1	1	1	202603250000	\N	\N	\N	\N	68	Y	160	cm	55	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01170397	\N	37	\N	\N	7	\N	\N	1	2026-03-25 09:49:02	\N	2026-03-25 09:54:19	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:26:16	2026-05-15 17:26:16	POSTIVE	0	\N	\N	窦性心律不齐 \r\n左前分支阻滞	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	63	101	165	110	416	426	87	-59	60	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3152007865224744443225844835983572571752	f9ab174e-66b0-4fc6-9dc4-ede5a31cbe2f	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500557	1	1	1	202603260000	\N	\N	\N	\N	57	Y	155	cm	60	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01170670	\N	14	\N	\N	6	\N	\N	1	2026-03-26 10:00:46	\N	2026-03-26 10:05:53	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:26:29	2026-05-15 17:26:29	POSTIVE	0	\N	\N	窦性心律 \r\nV1呈QS型 \r\nT波改变(II,III,aVF,V2,V3,V4,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	67	89	131	80	382	406	62	82	-27	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2071057443206853115724834767362926482335	7cda9662-8902-423a-bfea-caa56f62685b	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500548	1	2	6	202603180000	\N	\N	\N	\N	75	Y	159	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01163222	\N	9	\N	\N	7	\N	\N	1	2026-03-18 10:19:58	\N	2026-05-15 17:48:02	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:25:43	2026-05-15 17:25:43	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3202596342278149549826519732101564050156	e8b5c3cd-a411-4993-9785-2de3d439c4a4	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	728	365	89	215	134	65	161	68	15456	综合原因终止	0.8900	1	-0.6700	1	0.8100	1	2.5000	-34	-0.1513	-0.3893
\N	2026051500546	1	2	6	202603160000	\N	\N	\N	\N	64	Y	170	cm	66	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01161396	\N	53	\N	\N	6	\N	\N	1	2026-03-16 09:56:03	\N	2026-05-15 17:48:20	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:25:30	2026-05-15 17:25:30	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2478572040265887846531801091184181977079	31ab94a8-9f33-4c43-a42f-6715d16ec827	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	724	361	88	113	127	77	178	77	17622	综合原因终止	0.6800	1	-0.4600	1	0.1700	1	2.5000	1	0.2108	0.1782
\N	2026051500541	1	2	6	202603110001	\N	\N	\N	\N	52	Y	163	cm	69	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01167975	\N	35	\N	\N	6	\N	\N	1	2026-03-11 11:01:39	\N	2026-05-15 17:48:35	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:25:03	2026-05-15 17:25:03	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3320311165152234137426207966714234964827	ded5d27e-e242-4884-a2ca-cd9fc79abf25	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	724	362	77	99	134	91	154	93	12320	综合原因终止	0.1900	1	-0.2000	1	0.1500	1	3.0000	1	0.1970	0.0870
\N	2026052800001	1	1	5	202605280000	\N	\N	\N	\N	22	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2026-05-28 16:29:53	2026-05-28 16:29:53	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	78d70fcd-c848-49fb-ad59-313212e097f7	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026052800002	1	1	1	202605280001	\N	\N	\N	\N	22	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2026-05-28 16:30:22	2026-05-28 16:30:22	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	6ce4ce16-f8dd-4e6d-b01f-61b4d068dda2	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500559	1	1	1	202603270000	\N	\N	\N	\N	53	Y	155	cm	54	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-27 09:02:12	\N	2026-03-27 09:07:34	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:26:43	2026-05-15 17:26:43	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\nT波低平(II,III,aVF,V4,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	64	92	155	87	405	418	59	76	40	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3254857891276806130824078693382751049175	817ddf79-dae9-4335-9c75-7920ddecdbc0	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500560	1	1	1	202603270001	\N	\N	\N	\N	55	Y	170	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01170747	\N	42	\N	\N	7	\N	\N	1	2026-03-27 10:01:30	\N	2026-03-27 10:06:49	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:26:47	2026-05-15 17:26:47	POSTIVE	0	\N	\N	窦性心律 \r\nT波改变(III,aVF,V5)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	69	110	151	84	396	427	74	71	-14	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1379175698380831458932148544171110361421	f3620a82-2562-41b2-82f6-ebb8626e2c99	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500562	1	1	1	202603270002	\N	\N	\N	\N	52	Y	163	cm	62	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01170818	\N	01	\N	\N	7	\N	\N	1	2026-03-27 10:27:16	\N	2026-03-27 10:32:41	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:27:01	2026-05-15 17:27:01	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	65	101	152	75	432	451	64	66	69	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1359663297245545502330809654723535731258	aa747be0-e0e5-4039-9043-d172200f2658	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500564	1	1	1	202603300000	\N	\N	\N	\N	41	Y	159	cm	150	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01171186	\N	02	\N	\N	6	\N	\N	1	2026-03-30 09:54:17	\N	2026-03-30 09:59:48	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:27:15	2026-05-15 17:27:15	POSTIVE	0	\N	\N	窦性心律 \r\nV1呈QS型 \r\nr波递增不良(V2) \r\n心电轴右偏	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	82	90	155	75	379	445	74	95	12	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3062263274275318520227626319971214607176	88ae0b0f-772b-41fb-9658-8ef50225928f	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500565	1	1	1	202603310000	\N	\N	\N	\N	71	Y	155	cm	46	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01073635	\N	07	\N	\N	7	\N	\N	1	2026-03-31 09:50:21	\N	2026-03-31 09:55:44	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:27:19	2026-05-15 17:27:19	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\n短PR间期	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	75	64	115	78	402	450	41	67	69	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2761787555176089336024446647551387434185	08e5d60d-ef4d-46b8-bcec-1e2b40cd74c6	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500566	1	1	1	202603310001	\N	\N	\N	\N	63	Y	163	cm	74	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-31 14:11:03	\N	2026-03-31 14:16:19	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:27:24	2026-05-15 17:27:24	POSTIVE	0	\N	\N	窦性心动过速 \r\n异常Q波(V1) \r\nT波平坦(V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	114	100	169	86	336	464	57	4	25	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3364820848193076224930880180953626569703	89fdef1c-4d11-4217-bbe0-cb97031bfc48	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500568	1	1	1	202603310002	\N	\N	\N	\N	41	Y	168	cm	61	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-31 14:39:14	\N	2026-03-31 14:45:29	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:27:38	2026-05-15 17:27:38	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\n轻度ST段抬高(III,aVF) \r\n心电轴右偏	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	91	93	194	80	325	400	84	95	80	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1591471782242537601124346399541932530352	3cf66d99-84da-4477-b9a8-02bd1f15d48a	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500570	1	1	1	202603310003	\N	\N	\N	\N	22	Y	168	cm	59	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-31 15:42:27	\N	2026-03-31 15:48:01	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:27:53	2026-05-15 17:27:53	NORMAL	0	\N	\N	窦性心律不齐	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	63	99	139	76	378	388	69	90	68	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1502285802396389758322878366171635174242	5641bb77-6254-40db-abeb-ad395e87939e	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500571	1	2	6	202603310003	\N	\N	\N	\N	22	Y	168	cm	59	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-31 15:51:01	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-05-15 17:27:54	2026-05-15 17:27:54	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	72	94	131	83	386	425	78	96	58	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.4183024925161107693525860444931768400455	080a8ccb-568e-4f26-81eb-05ad12b6fb23	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500573	1	1	1	202604020000	\N	\N	\N	\N	67	Y	169	cm	62	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01171774	\N	17	\N	\N	6	\N	\N	1	2026-04-02 09:57:55	\N	2026-04-02 10:03:12	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:28:08	2026-05-15 17:28:08	POSTIVE	0	\N	\N	窦性心律 \r\n一度房室传导阻滞	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	63	108	214	90	416	426	29	57	60	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.4130385817386140086721873975141096990644	c2f3eaa2-5594-48fe-8d28-95faaa355507	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500574	1	1	1	202604020001	\N	\N	\N	\N	46	Y	172	cm	72	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-02 10:10:34	\N	2026-04-02 10:15:55	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:28:12	2026-05-15 17:28:12	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	65	100	159	81	382	400	69	83	68	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1509550527190325112922068595143051153659	11e9380a-5326-432b-88f5-47c2be38f485	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500576	1	1	1	202604030000	\N	\N	\N	\N	54	Y	160	cm	69	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-03 09:44:33	\N	2026-04-03 09:49:51	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:28:27	2026-05-15 17:28:27	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\nV1呈QS型	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	66	95	165	91	388	408	49	88	55	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1544865554342709348821651167921688250182	23a3f7bc-8fba-4bdd-a38a-39fc4bd89735	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500578	1	1	1	202604040000	\N	\N	\N	\N	60	Y	158	cm	52	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-04 14:34:28	\N	2026-04-04 14:39:51	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:28:41	2026-05-15 17:28:41	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	75	77	122	88	411	459	54	51	25	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3766025922120488432721967830811323777301	382a3fbc-3c54-4ea3-8a7e-f53d9aee14a5	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500569	1	2	6	202603310002	\N	\N	\N	\N	41	Y	168	cm	61	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-31 14:47:45	\N	2026-05-15 17:45:41	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:27:49	2026-05-15 17:27:49	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1951668481322006529126090442251247552839	d927ca25-42e1-48ae-8935-93cf087139fd	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(40-90)	789	426	92	127	119	85	154	87	19404	综合原因终止	0.3500	0	-0.1600	0	0.1200	2	4.4000	2	0.3782	0.2988
\N	2026051500575	1	2	6	202604020001	\N	\N	\N	\N	46	Y	172	cm	72	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-02 10:18:53	\N	2026-04-02 10:31:43	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-05-15 17:28:23	2026-05-15 17:28:23	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1324128726147967828727406917151956835620	641a7dc3-5aa3-4241-baa8-77d6af0097e0	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500567	1	2	6	202603310001	\N	\N	\N	\N	63	Y	163	cm	74	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-31 14:20:08	\N	2026-05-15 17:45:59	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:27:34	2026-05-15 17:27:34	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3179503483372416774330667287791117345584	22fb908c-682c-4800-b90e-310aea9942e1	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(40-90)	746	383	106	132	133	78	167	81	21877	达到目标心率	0.3300	2	-0.2000	1	0.2100	2	3.5000	-4	0.1867	0.1491
\N	2026051500561	1	2	6	202603270001	\N	\N	\N	\N	55	Y	170	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01170747	\N	42	\N	\N	7	\N	\N	1	2026-03-27 10:08:58	\N	2026-05-15 17:46:35	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:26:57	2026-05-15 17:26:57	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2621288701212364715721820529981755880322	5352868d-76e9-4f76-8c05-b9284c25d9ff	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(40-90)	740	370	66	100	0	0	115	79	8625	综合原因终止	0.2500	1	-0.2500	0	0.1100	2	3.9000	1	0.3174	0.2618
\N	2026051500558	1	2	6	202603260001	\N	\N	\N	\N	57	Y	155	cm	60	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01170670	\N	14	\N	\N	6	\N	\N	1	2026-03-26 10:15:02	\N	2026-05-15 17:46:57	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:26:40	2026-05-15 17:26:40	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1910522433409726525329179325253935009819	f6e519a2-9159-4ee0-88b4-493fe3da2bce	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	726	363	78	137	175	92	183	92	23100	综合原因终止	0.2100	2	-0.3700	0	0.1600	2	3.0000	1	0.1393	0.0121
\N	2026061000001	1	2	6	202606100000	\N	\N	\N	\N	22	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2026-06-10 11:41:24	2026-06-10 11:41:24	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	ab78660e-b096-4781-b1c6-9abc7924a0da	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026061800002	1	2	6	202606180001	\N	\N	\N	\N	22	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2026-06-18 10:51:05	2026-06-18 10:51:05	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	b82f7660-c098-431a-94d2-3d2d1e64154a	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500579	1	1	1	202604040000	\N	\N	\N	\N	60	Y	158	cm	52	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-04 14:41:16	\N	2026-04-04 14:46:49	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:28:44	2026-05-15 17:28:44	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	72	81	126	88	418	458	54	53	39	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2192490729318146180429478703304179754670	816ce285-fae0-4081-8c56-972030150b4f	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500581	1	1	1	202604040001	\N	\N	\N	\N	60	Y	170	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-04 15:12:17	\N	2026-04-04 15:17:36	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:28:59	2026-05-15 17:28:59	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	77	104	193	86	360	409	81	83	73	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1272065519311323988126309908571276026917	d1de6300-42af-4c94-8cff-864f991b84b9	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500583	1	1	1	202604040002	\N	\N	\N	\N	34	Y	157	cm	54	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-04 15:42:38	\N	2026-04-04 15:48:15	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:29:13	2026-05-15 17:29:13	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	83	96	158	75	368	433	72	90	70	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.4107261688216139750124259862571698620790	9ed5e7ad-7221-4264-b0c9-7231b0366bda	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500584	1	1	1	202604070000	\N	\N	\N	\N	55	Y	170	cm	72	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01172492	\N	47	\N	\N	7	\N	\N	1	2026-04-07 09:53:57	\N	2026-04-07 09:59:15	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:29:17	2026-05-15 17:29:17	NORMAL	0	\N	\N	窦性心动过缓	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	55	106	160	93	415	400	61	76	12	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1203263827194833687723119468401655779576	7739c7c5-4fc9-457c-afc3-7e51ed7bdab4	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500585	1	1	1	202604070001	\N	\N	\N	\N	62	Y	150	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01172210	\N	49	\N	\N	6	\N	\N	1	2026-04-07 10:05:32	\N	2026-04-07 10:10:39	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:29:21	2026-05-15 17:29:21	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	72	106	146	88	380	418	54	52	41	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1582015817330073889623037860982325360209	cc8e8ec4-1687-4c7a-971f-5b82be4307d5	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500587	1	1	1	202604080000	\N	\N	\N	\N	44	Y	168	cm	72	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-08 14:48:15	\N	2026-04-08 14:53:41	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:29:35	2026-05-15 17:29:35	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	67	111	181	93	390	414	70	84	62	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1746763276360974030523172492723725402272	e9c6e8e0-404f-4cda-828f-9d8a55eb322b	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500589	1	1	1	202604090000	\N	\N	\N	\N	61	Y	157	cm	62	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01172918	\N	06	\N	\N	7	\N	\N	1	2026-04-09 09:53:08	\N	2026-04-09 09:58:22	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:29:49	2026-05-15 17:29:49	POSTIVE	0	\N	\N	窦性心律 \r\nT波改变(I,II,aVL,V3,V4,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	70	112	160	88	359	389	65	15	-27	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1568091476178192957222835503741142816369	3cbcaa9a-44b4-48f6-80c5-35da079771b1	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500590	1	1	1	202604090001	\N	\N	\N	\N	56	Y	156	cm	66	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01172964	\N	16	\N	\N	6	\N	\N	1	2026-04-09 10:02:46	\N	2026-04-09 10:07:59	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:29:53	2026-05-15 17:29:53	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\nV1呈QS型	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	78	87	127	80	378	431	54	-1	14	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2565896138379212972029412018452246140375	bc2df2b6-decc-4e44-93b8-9bac63c0fc70	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500592	1	1	1	202604090002	\N	\N	\N	\N	42	Y	172	cm	80	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-09 14:07:05	\N	2026-04-09 14:12:19	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:30:07	2026-05-15 17:30:07	POSTIVEDUBIOUS	0	\N	\N	窦性心动过速 \r\nT波低平(V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	108	115	174	88	310	416	67	76	75	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1512895470416149078222325774292757163154	c131c7dd-42ff-48ed-8ad1-ed9d78a6517e	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500596	1	1	1	202604090004	\N	\N	\N	\N	53	Y	163	cm	72	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-09 15:04:25	\N	2026-04-09 15:11:24	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:30:36	2026-05-15 17:30:36	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\n短PR间期 \r\n心电轴右偏	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	66	78	119	80	389	409	74	91	70	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1335901551368202800331381216561019438854	6256f271-a1cb-4361-9f2a-b404c92df0ff	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500598	1	1	1	202604100000	\N	\N	\N	\N	58	Y	163	cm	73	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01173200	\N	13	\N	\N	6	\N	\N	1	2026-04-10 09:57:09	\N	2026-04-10 10:02:59	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:30:49	2026-05-15 17:30:49	POSTIVE	0	\N	\N	心房颤动 \r\n室性期前收缩 \r\n左心室肥厚 \r\n可能继发性T波改变	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	56	0	0	93	446	434	0	66	-77	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1391855390285286599822308730741501135480	05432048-df0b-404a-a614-1225bb1d753b	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500599	1	1	1	202604150000	\N	\N	\N	\N	50	Y	161	cm	68	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01173994	\N	52	\N	\N	6	\N	\N	1	2026-04-15 09:53:15	\N	2026-04-15 09:55:02	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:30:50	2026-05-15 17:30:50	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\nT波低平(V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	78	101	143	85	354	404	53	84	44	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1319790136181338519223406565712098207043	49557889-ac08-4dc0-b06b-41a0f5201500	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500593	1	2	6	202604090002	\N	\N	\N	\N	42	Y	172	cm	80	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-09 14:15:54	\N	2026-05-15 17:42:16	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:30:17	2026-05-15 17:30:17	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2583171346161141573630226503973933903462	0901924d-e0e0-4fba-876f-98e84a27007a	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	745	382	105	141	109	77	136	77	15232	综合原因终止	0.2300	0	-0.1300	0	0.2300	0	3.8000	-4	0.4256	0.3538
\N	2026051500591	1	2	6	202604090000	\N	\N	\N	\N	61	Y	157	cm	62	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01172918	\N	06	\N	\N	7	\N	\N	1	2026-04-09 10:11:22	\N	2026-05-15 17:42:51	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:30:03	2026-05-15 17:30:03	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1194659336187146596026424101271151659120	bea3cce5-f4ba-45ef-a325-3a773548a802	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	726	361	76	168	128	88	141	90	15488	综合原因终止	0.3300	1	-0.3900	2	0.2800	1	2.9000	-4	0.0938	-0.0493
\N	2026051500586	1	2	6	202604070001	\N	\N	\N	\N	62	Y	150	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	49	\N	01172210	\N	\N	6	\N	\N	1	2026-04-07 10:15:30	\N	2026-05-15 17:43:29	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:29:31	2026-05-15 17:29:31	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2248370165251509319224392539524048650839	6dab5916-26ca-4b9a-9054-296341ad59e5	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	754	392	81	121	133	81	136	81	16456	综合原因终止	0.1800	1	-0.2200	1	0.1300	1	3.1000	1	0.0053	-0.1544
\N	2026051500582	1	2	6	202604040001	\N	\N	\N	\N	60	Y	170	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-04 15:21:33	\N	2026-05-15 17:44:14	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:29:09	2026-05-15 17:29:09	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2269034668130162773330692553981518020571	397a1638-ffec-4493-94ca-2c8602b8a5e6	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(40-90)	727	361	87	156	148	90	182	90	21476	达到目标心率	0.5700	2	-0.1200	1	0.3800	2	6.8000	-9	0.2694	0.2252
\N	2026061800003	1	2	6	202606180002	\N	\N	\N	\N	22	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	ECG	2026-06-18 10:59:30	2026-06-18 10:59:30	\N	0	\N	\N	\N	\N	\N	\N	UNUPLOADED	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	38d63d8d-e886-4fd9-b74a-3b4e5e233681	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500580	1	2	6	202604040000	\N	\N	\N	\N	60	Y	158	cm	52	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-04 14:52:05	\N	2026-04-04 15:07:00	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-05-15 17:28:55	2026-05-15 17:28:55	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2680519803189674793026512693841332524765	df634be1-759e-4b4a-9dfd-5feedc196e0f	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500594	1	1	1	202604090003	\N	\N	\N	\N	58	Y	168	cm	79	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-09 14:35:13	\N	2026-04-09 14:40:28	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:30:21	2026-05-15 17:30:21	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	74	108	139	103	393	436	67	74	50	123	305	1831	1163	1.3.6.1.4.1.34556.1.3717890423175618771226556866541549752016	e9918295-28f8-438c-aa30-e7165fdc6974	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500600	1	1	1	202604150001	\N	\N	\N	\N	69	Y	156	cm	50	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01109606	\N	23	\N	\N	7	\N	\N	1	2026-04-15 10:23:52	\N	2026-04-15 10:29:07	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:30:54	2026-05-15 17:30:54	POSTIVE	0	\N	\N	窦性心律 \r\n房性期前收缩	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	79	108	153	87	387	444	68	76	66	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.4253887764225884919923581867011257226008	6d922e0c-2b65-4216-bab5-9c8928ac7abe	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500601	1	1	1	202604170000	\N	\N	\N	\N	55	Y	157	cm	80	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01174116	\N	03	\N	\N	6	\N	\N	1	2026-04-17 10:24:08	\N	2026-04-17 10:29:25	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:30:58	2026-05-15 17:30:58	POSTIVE	0	\N	\N	窦性心动过缓 \r\nT波改变(II,III,aVF,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	56	109	169	91	457	445	51	40	-2	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1480752822258436358425544371192683764593	6c46b557-7b25-4d3e-9de0-d0512d7055ab	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500603	1	1	1	202604220000	\N	\N	\N	\N	54	Y	158	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01175053	\N	43	\N	\N	7	\N	\N	1	2026-04-22 10:06:43	\N	2026-04-22 10:12:06	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:31:06	2026-05-15 17:31:06	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	66	106	139	77	413	433	67	71	74	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1535414581175887302824737904913050249133	d7961fd5-5542-49c4-93b3-903a9247a377	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500572	1	2	6	202603310003	\N	\N	\N	\N	22	Y	168	cm	58	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-03-31 15:53:53	\N	2026-05-15 17:45:18	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:28:04	2026-05-15 17:28:04	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2010419170151757003025734084951216666455	5a4fc719-6e93-4c31-813b-cb89bce93f68	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	784	402	82	169	118	71	137	71	20280	达到目标心率	0.4200	1	-0.3700	1	0.2600	1	5.1000	-4	0.3604	0.2996
\N	2026051500563	1	2	6	202603270002	\N	\N	\N	\N	52	Y	163	cm	62	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01170818	\N	01	\N	\N	6	\N	\N	1	2026-03-27 10:36:27	\N	2026-05-15 17:46:16	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:27:11	2026-05-15 17:27:11	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1520473753119886907927320267391579975087	0ab6b499-701a-46e5-98f7-4b5412ea1cc0	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	748	384	80	129	113	80	186	80	22692	综合原因终止	0.3500	2	-0.1400	2	0.3200	0	3.5000	-9	0.1506	0.0342
\N	2026051500538	1	2	6	202603100000	\N	\N	\N	\N	41	Y	164	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01168108	\N	11	\N	\N	6	\N	\N	1	2026-03-10 09:55:35	\N	2026-05-15 17:48:53	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:24:45	2026-05-15 17:24:45	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1640007476400485684828764736413650140454	d6b9bf9f-9386-4a4e-bba6-6ef20b3294c6	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	725	361	89	162	121	90	167	90	26720	达到目标心率	0.3100	1	-0.7500	1	0.2100	1	4.3000	-4	0.2987	0.2160
\N	2026051500597	1	2	6	202604090004	\N	\N	\N	\N	53	Y	163	cm	72	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-09 15:15:20	\N	2026-05-15 17:40:56	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:30:46	2026-05-15 17:30:46	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3500787172112874690822078392283590542898	35f77302-1386-4f31-9e19-6f61dcf78a97	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	749	387	72	143	117	106	143	106	20449	达到目标心率	0.1200	1	-0.1200	1	0.0300	2	3.6000	6	0.1331	0.0126
\N	2026051500588	1	2	6	202604080000	\N	\N	\N	\N	44	Y	168	cm	72	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-08 14:56:52	\N	2026-05-15 17:43:09	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:29:46	2026-05-15 17:29:46	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1202623108379540648628107781192324679099	66392fbb-021e-4041-b052-1f2f8d5d5d86	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(40-90)	806	443	73	144	122	71	157	71	14601	综合原因终止	0.1900	0	-0.1300	2	0.1100	1	5.5000	2	0.3293	0.2494
\N	2026051500536	1	2	6	202603090003	\N	\N	\N	\N	49	Y	180	cm	85	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01072905	\N	09	\N	\N	6	\N	\N	1	2026-03-09 10:29:39	\N	2026-05-15 17:49:16	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:24:32	2026-05-15 17:24:32	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2741601024130102522328231812011537133223	e64eccdc-cbd7-443b-a683-500690f4640f	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(40-90)	731	369	97	132	149	104	171	105	22572	综合原因终止	0.1900	1	-0.0800	0	0.0600	2	4.6000	6	0.3820	0.3181
\N	2026051500525	1	2	6	202602280000	\N	\N	\N	\N	52	Y	160	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-28 14:21:05	\N	2026-05-15 17:54:21	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:23:23	2026-05-15 17:23:23	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2140706487278562724631169122511421410996	9f55eac1-1337-49db-84df-fd4334c017c7	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	790	422	78	144	120	80	126	80	16920	达到目标心率	0.3200	0	-0.6200	1	0.3200	0	3.1000	-8	0.0705	-0.0568
\N	2026051500556	1	2	6	202603250000	\N	\N	\N	\N	68	Y	160	cm	55	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01170397	\N	37	\N	\N	7	\N	\N	1	2026-03-25 09:59:26	\N	2026-05-15 17:47:16	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:26:26	2026-05-15 17:26:26	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3494312345280456566726668573143063469822	432c63ef-1fa4-40f9-88f5-cdffac94fb9d	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(60-110)	736	365	66	119	118	76	130	76	13570	综合原因终止	0.2400	1	-0.2400	1	0.0800	2	4.0000	6	0.1340	0.1169
\N	2026051500552	1	2	6	202603230000	\N	\N	\N	\N	55	Y	173	cm	90	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01169829	\N	46	\N	\N	6	\N	\N	1	2026-03-23 09:52:52	\N	2026-05-15 17:47:37	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:26:04	2026-05-15 17:26:04	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1672962139225426130121849452973793916321	d28329ed-ae3c-4be1-8db3-cb479f501000	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	727	362	67	104	144	87	180	87	16380	综合原因终止	0.2300	1	-0.6800	1	0.1400	1	2.5000	1	0.3299	0.2753
\N	2026051500577	1	2	6	202604030000	\N	\N	\N	\N	54	Y	160	cm	68	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-03 09:51:37	\N	2026-05-15 17:44:47	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:28:37	2026-05-15 17:28:37	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3435081659402386128125984038203478552764	a38ec991-4fe6-4356-9892-380b245e774e	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	747	385	75	126	133	89	156	89	16758	综合原因终止	0.4700	1	-0.9500	1	0.3500	1	5.3000	-9	0.3059	0.2467
\N	2026051500519	1	2	6	202602270004	\N	\N	\N	\N	56	Y	163	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	0116210	\N	18	\N	\N	6	\N	\N	1	2026-02-27 11:19:24	\N	2026-05-15 17:55:42	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:22:40	2026-05-15 17:22:40	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1445613312157627673429676358721604489915	0b40481b-2389-4250-8618-973486b9ac0e	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	740	376	100	125	132	88	140	99	16875	综合原因终止	0.1700	1	-0.2000	2	0.0700	1	2.5000	6	0.1221	-0.0056
\N	2026051500602	1	1	1	202604200000	\N	\N	\N	\N	51	Y	152	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01174735	\N	01	\N	\N	6	\N	\N	1	2026-04-20 10:36:17	\N	2026-04-20 10:41:51	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:31:02	2026-05-15 17:31:02	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	61	101	149	79	420	424	72	80	58	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2004529428225177026828333291821278993165	3ff9d48e-6b29-4ffb-9652-4c139921abe4	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500595	1	2	6	202604090003	\N	\N	\N	\N	58	Y	168	cm	79	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-09 14:43:56	\N	2026-05-15 17:41:14	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:30:32	2026-05-15 17:30:32	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3783558537230950530627798915204119958475	c4698b67-501f-408a-a383-8e581b390f6b	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	745	375	84	140	125	85	180	88	25200	达到目标心率	0.1000	1	-0.3300	2	0.0400	1	3.0000	6	0.2726	0.2223
\N	2026061500003	1	2	6	202605200006	\N	\N	\N	\N	60	Y	172	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-05-20 12:27:06	\N	2026-05-20 12:42:25	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-06-15 21:08:21	2026-06-15 21:08:21	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1574162743151173734929019622673879964773	a8860279-2a29-4a58-8420-00a2f79220de	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500516	1	2	6	202602270000	\N	\N	\N	\N	57	Y	170	cm	80	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	0116600	\N	53	\N	\N	6	\N	\N	1	2026-02-27 10:06:43	\N	2026-05-15 17:56:00	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:22:22	2026-05-15 17:22:22	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1115362261337846577630433180981778789370	9573fa21-ea57-441b-8465-0587286454b4	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(40-90)	728	365	77	116	106	68	142	71	16472	综合原因终止	0.1500	1	-0.2600	1	0.0800	1	4.0000	6	0.3015	0.2502
\N	2026051500508	1	2	6	202602250000	\N	\N	\N	\N	63	Y	165	cm	52	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01165145	\N	53	\N	\N	7	\N	\N	1	2026-02-25 10:23:32	\N	2026-05-15 17:56:56	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:21:32	2026-05-15 17:21:32	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1909384993220445343431681183251185595827	e828df55-159c-4759-8a9a-9169f0c91a76	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	738	369	55	115	165	93	172	93	14476	综合原因终止	0.6400	1	-1.1600	1	0.5500	1	5.3000	-19	0.0468	-0.1089
\N	2026060300002	1	1	1	202605200000	\N	\N	\N	\N	54	Y	175	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-05-20 09:21:31	\N	2026-05-20 09:26:39	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-06-03 15:02:29	2026-06-03 15:02:29	POSTIVE	0	\N	\N	窦性心动过缓伴不齐 \r\n异常q波(V1)	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	59	118	187	94	411	408	83	80	69	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3627452928255520190225339571521111628488	62115aa4-ac25-4e20-9f46-721b06331ae9	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026060300007	1	2	6	202605200007	\N	\N	\N	\N	53	Y	175	cm	80	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-05-20 14:24:18	\N	2026-05-20 15:00:44	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-06-03 15:03:06	2026-06-03 15:03:06	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1771207503189099490432081084081492831483	292879d0-d953-4e48-904e-d2e9c9f8dfa9	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026060300005	1	2	6	202605200005	\N	\N	\N	\N	55	Y	175	cm	90	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-05-20 11:46:36	\N	2026-05-20 11:59:03	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-06-03 15:02:52	2026-06-03 15:02:52	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.4120849774420742830231947007893492076777	5fac25af-74e8-456c-9e1d-2a4afc748e6a	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026060300006	1	1	1	202605200008	\N	\N	\N	\N	53	Y	174	cm	80	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-05-20 14:09:29	\N	2026-05-20 14:14:17	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-06-03 15:02:56	2026-06-03 15:02:56	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	78	116	189	105	388	443	73	62	64	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3478536824145005444523333971281879432283	07daf9f5-062e-4cc5-8966-1e62b75e737f	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026051500506	1	2	6	202602110000	\N	\N	\N	\N	63	Y	170	cm	84	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	01163872	\N	04	\N	\N	6	\N	\N	1	2026-02-11 10:24:39	\N	2026-05-15 17:57:15	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:21:18	2026-05-15 17:21:18	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.4283913888167071555824615950612438331857	0a12bb17-15de-42e0-8070-793f73125dd5	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(40-90)	729	361	70	136	147	91	189	92	21574	达到目标心率	0.2400	2	-0.6100	2	0.1600	2	4.5000	1	0.2263	0.1905
\N	2026051500504	1	2	6	202602030002	\N	\N	\N	\N	53	Y	170	cm	73	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-02-03 11:30:23	\N	2026-05-15 17:57:34	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-05-15 17:21:04	2026-05-15 17:21:04	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1204584179183345204530390967032942946721	55615e2b-486b-449b-a60e-8c005043cc37	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	(30-70)	758	394	91	120	129	91	180	91	20880	综合原因终止	0.2400	1	-0.2100	1	0.0800	1	3.8000	6	0.3038	0.2417
\N	2026060300001	1	1	1	202603110001	\N	\N	\N	\N	77	Y	167	cm	68	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	2327293	\N	一抢-27	\N	\N	\N	\N	\N	1	2026-03-11 11:47:14	\N	2026-03-11 11:52:25	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-06-03 15:02:25	2026-06-03 15:02:25	POSTIVE	0	\N	\N	窦性心律 \r\nV1呈QS型 \r\nr波递增不良(V2)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	93	88	157	77	358	447	71	8	64	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1550329325313355515924362280641794704078	4f4c2118-1987-4f6b-af27-86123002e24f	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026060300004	1	1	1	202605200004	\N	\N	\N	\N	55	Y	175	cm	90	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-05-20 11:37:02	\N	2026-05-20 11:42:19	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-06-03 15:02:42	2026-06-03 15:02:42	NORMAL	0	\N	\N	窦性心动过缓	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	55	107	175	94	428	410	21	34	7	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1443357490256575088127038840353923842346	2af5339e-2293-4f5c-a101-b4abd897de54	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026060800003	1	1	1	202511170002	\N	\N	\N	\N	55	Y	166	cm	71	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	3	\N	\N	\N	\N	\N	\N	\N	\N	1	2025-11-17 07:52:07	\N	2025-11-18 09:35:14	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-06-08 14:50:42	2026-06-08 14:50:42	POSTIVE	0	PRINTED	\N	窦性心律 \r\nPtfV1增大 \r\n异常Q波(V1) \r\n室性期前收缩二联律 \r\n右心房肥大 \r\n显著心电轴右偏	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	86	101	143	97	357	428	61	127	44	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3752823589258272516332187905382736806830	3816617b-a373-45b1-8c0a-6562575bbb8d	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026060300003	1	2	6	202605200002	\N	\N	\N	\N	54	Y	175	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-05-20 09:34:16	\N	2026-05-20 09:46:48	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-06-03 15:02:39	2026-06-03 15:02:39	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2005992087128699897628123649401265668965	b59916b4-e672-4637-b418-fead11566c2a	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026061100001	1	1	1	202606050000	\N	\N	\N	\N	51	Y	172	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-06-05 14:11:10	\N	2026-06-05 14:23:05	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-06-11 11:48:20	2026-06-11 11:48:20	POSTIVE	0	\N	\N	窦性心律 \r\nT波改变(I,aVL,V4,V5,V6)	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	77	119	176	104	385	436	65	76	103	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1483922208168558874631565412763277433236	9abce334-1dbb-4975-bafc-dab1ded14827	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026060800002	1	2	6	202511170001	\N	\N	\N	\N	55	Y	166	cm	71	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	3	\N	\N	\N	\N	\N	\N	\N	\N	1	2025-11-17 07:34:56	\N	2025-11-18 09:35:35	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-06-08 14:50:40	2026-06-08 14:50:40	UNKNOWN	0	PRINTED	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1439645867314640027521624652133082565484	f410df93-dc9f-461d-8775-b89641ce8cb8	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026061100002	1	1	1	202606050001	\N	\N	\N	\N	51	Y	172	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-06-05 14:25:53	\N	2026-06-05 14:31:04	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-06-11 11:48:25	2026-06-11 11:48:25	POSTIVE	0	\N	\N	窦性心律 \r\nP波增宽 \r\nT波改变(I,aVL,V4,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	75	121	179	106	394	441	60	72	105	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2435882848124789048631623285244087890587	ee0bbf50-f66c-4a17-9228-04d4e739365c	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026061100003	1	2	6	202606050002	\N	\N	\N	\N	51	Y	172	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-06-05 14:41:03	\N	2026-06-05 17:28:39	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-06-11 11:48:34	2026-06-11 11:48:34	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2241519676102126670023195560863539669313	54f24b67-f448-40c0-bf83-6d20a3e56275	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026061100004	1	1	1	202606050003	\N	\N	\N	\N	51	Y	172	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-06-05 14:59:15	\N	2026-06-05 15:04:25	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-06-11 11:48:39	2026-06-11 11:48:39	POSTIVE	0	\N	\N	窦性心律 \r\nT波改变(I,aVL,V4,V5)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	90	115	169	100	371	454	63	76	96	694	1155	1351	1152	1.3.6.1.4.1.34556.1.3756061411185239400525827702361872886554	d8f0fbab-0cbb-4b3e-8826-d183e5dc9ba8	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072300154	1	2	6	202607210004	\N	\N	\N	\N	24	Y	173	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-21 13:31:46	\N	2026-07-21 13:44:11	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-23 20:05:25	2026-07-23 20:05:25	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3474271032184425173022112880812192680474	4e86ee2f-0a0c-4e27-b86a-23c8ec6ec61a	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026061500001	1	2	6	202601290002	\N	\N	\N	\N	70	Y	150	cm	49	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	02179659	\N	23	\N	\N	8	\N	\N	1	2026-01-29 17:06:05	\N	2026-01-29 17:18:55	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-06-15 14:45:38	2026-06-15 14:45:38	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3145449155152470104928283091371390391814	56e821f8-2256-4cd3-a306-61050c8c6894	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026061500002	1	1	1	202605200005	\N	\N	\N	\N	60	Y	172	cm	70	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-05-20 12:17:19	\N	2026-05-20 12:22:10	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-06-15 21:08:08	2026-06-15 21:08:08	POSTIVEDUBIOUS	0	\N	\N	窦性心律 \r\nV1呈QS型	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	63	114	180	85	406	419	83	70	71	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3557453687153367999022404966911117611377	2ca0c8ff-7b34-4245-bc7c-7542b50dc148	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026070800001	1	1	1	202603030000	\N	\N	\N	\N	62	Y	165	cm	62	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	02183845	\N	15	\N	\N	1	\N	\N	1	2026-03-03 11:37:51	\N	2026-03-03 11:41:37	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-08 16:32:19	2026-07-08 16:32:19	POSTIVE	0	\N	\N	窦性心律 \r\n室性期前收缩 \r\nT波改变(I,aVL,V3,V4,V5)	\N	\N	NONCONSULT	\N	EXPORTED	CHANGED	UNCHANGED	\N	UNDELIVERIED	80	106	144	87	360	416	68	-20	54	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1301437981265710889324722892673503531361	9518a0f2-d0ad-4fb2-8b65-efcce2af7ff6	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026070800002	1	2	6	202603030000	\N	\N	\N	\N	62	Y	165	cm	62	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	02183845	\N	15	\N	\N	1	\N	\N	1	2026-03-03 11:45:45	\N	2026-03-03 11:58:05	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-08 16:32:29	2026-07-08 16:32:29	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	EXPORTED	CHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1731291158324719467226747057301801761727	1f3ec056-9f30-48b9-8735-f505b655750d	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026071400002	1	2	6	202607140004	\N	\N	\N	\N	54	Y	150	cm	50	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-14 10:06:42	\N	2026-07-14 10:46:49	ECG	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-14 15:54:51	2026-07-14 15:54:51	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1621144865193069373322818198211812892848	1a836f11-8c70-4937-a748-d512eeb21c28	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	女(40-90)	723	361	61	149	136	77	171	77	22743	达到目标心率	0.1700	1	-0.2700	1	0.1200	1	5.8000	1	0.1778	0.0618
\N	2026071400001	1	1	1	202607140003	\N	\N	\N	\N	54	Y	150	cm	50	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-14 09:55:14	\N	2026-07-14 10:00:22	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-14 15:54:41	2026-07-14 15:54:41	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	61	111	165	79	418	424	56	31	44	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3785236589414464470225245390422233164827	84c333f0-c97c-4f45-9cc7-f12a2a1e197c	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026071500004	1	1	1	1509990	\N	\N	\N	\N	64	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	1	\N	\N	\N	\N	\N	\N	\N	\N	1	2024-07-11 16:29:47	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-15 17:57:48	2026-07-15 17:57:48	POSTIVE	0	\N	\N	心房颤动 \r\n异常q波(V1) \r\n轻度ST段压低(V5,V6) \r\nT波改变(I,aVL,V5,V6) \r\n心电轴左偏	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	72	0	0	126	445	488	0	-86	120	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3319108062410709563328234481992849268644	bb4e048a-2ded-4f06-8c73-95a425043a5b	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026071500003	1	1	1	1515814	\N	\N	\N	\N	51	Y	172	cm	74	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2024-05-11 17:03:11	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-15 17:57:44	2026-07-15 17:57:44	POSTIVECRITICAL	0	\N	\N	窦性心动过缓 \r\n一度房室传导阻滞 \r\n异常q/Q波(V1,V2,V3,V4) \r\n急性前间壁心肌梗死 \r\n前壁心肌梗死 \r\n轻度ST段抬高(III,aVF,V1,V2,V3) \r\nT波改变(I,aVL,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	53	116	255	111	492	464	10	-13	76	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1997494033259642343827123583251851974231	5188af93-cd24-4299-828b-1bd1ed384edc	E	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072000003	1	2	6	202607150000	\N	\N	\N	\N	46	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-15 15:42:56	\N	2026-07-15 15:55:51	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-20 17:21:43	2026-07-20 17:21:43	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1150255762116050690326645687093023335893	dc84741c-fd96-436d-81ba-9377fde70195	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072000001	1	2	6	202607140000	\N	\N	\N	\N	39	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-14 15:17:53	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-20 17:21:31	2026-07-20 17:21:31	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3226473403392588536629551365943345699753	5c655031-4710-43ab-a854-03a035f98655	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026071500002	1	1	1	1502461	\N	\N	\N	\N	60	Y	156	cm	72	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2024-03-12 12:29:43	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-15 17:57:40	2026-07-15 17:57:40	POSTIVE	0	\N	\N	窦性心律 \r\n一度房室传导阻滞 \r\n完全性左束支阻滞	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	81	120	222	155	424	494	75	-39	109	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2798449563160786595132068930992073703995	930eb5fd-eb28-45a6-8267-f8b07507b10f	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072000002	1	2	6	202607140001	\N	\N	\N	\N	44	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-14 15:34:01	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-20 17:21:37	2026-07-20 17:21:37	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3450661131193358047728897603711264481532	9cc9263d-79bf-444a-9ce7-0eba7eedffe3	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026071500001	1	1	1	531859	\N	\N	\N	\N	70	Y	170	cm	67	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2023-11-08 09:17:51	\N	2026-07-15 17:58:48	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-15 17:56:38	2026-07-15 17:56:38	POSTIVE	0	\N	\N	心房起搏心律 \r\nT波倒置(II,III,aVF,V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	54	146	217	116	420	401	82	54	-70	878	1146	1591	966	1.3.6.1.4.1.34556.1.2586684526227798400723173864443381556045	a9fc041a-4dfa-45c1-9111-b2416ba8f6ce	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072000004	1	2	6	202607150002	\N	\N	\N	\N	32	Y	\N	cm	\N	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-15 16:13:12	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-20 17:21:49	2026-07-20 17:21:49	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2109917236151722698025243477692666202939	e6f3e326-6897-406f-aef6-fa68b8df8a78	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600002	1	1	1	202607240001	\N	\N	\N	\N	37	Y	180	cm	76	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 10:52:09	\N	2026-07-24 10:57:16	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-26 16:01:54	2026-07-26 16:01:54	POSTIVEDUBIOUS	0	\N	\N	窦性心动过缓 \r\nP波增宽 \r\nT波低平(V5,V6)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	56	125	207	93	445	430	40	83	67	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2336914799140601300924715326931748284368	96b67a9d-31f1-4a63-a452-e051b42d1e33	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600003	1	2	6	202607240002	\N	\N	\N	\N	37	Y	180	cm	76	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 11:01:41	\N	2026-07-24 11:14:44	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-26 16:02:05	2026-07-26 16:02:05	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2412337611354079915724540316904201092781	5726f0ba-5f7c-4d14-8cfb-fa3222e4e600	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600004	1	1	1	202607240003	\N	\N	\N	\N	29	Y	178	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 11:18:37	\N	2026-07-24 11:23:43	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-26 16:02:09	2026-07-26 16:02:09	POSTIVE	0	\N	\N	窦性心动过缓 \r\nT波改变(I,II,aVL)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	59	86	164	97	465	463	52	75	161	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2527379182399528825125765689441222975158	0739ea18-c29a-46d6-b7e0-48f28e80c5e6	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600006	1	1	1	202607240005	\N	\N	\N	\N	16	Y	172	cm	64	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 11:43:25	\N	2026-07-24 12:32:06	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-26 16:02:22	2026-07-26 16:02:22	POSTIVE	0	\N	\N	窦性心律不齐 \r\nST段抬高(II,aVF,V3,V4,V5,V6) \r\nT波高尖(II,V3,V4,V5)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	63	104	186	95	396	407	64	89	65	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1671767855280069924926726299691568106343	e8163592-bf48-4599-a813-daf5e7338bd1	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600007	1	2	6	202607240006	\N	\N	\N	\N	37	Y	180	cm	76	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 11:53:18	\N	2026-07-24 12:05:56	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-26 16:02:32	2026-07-26 16:02:32	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1108227878429341105922965895474024508595	026776dc-bedc-403d-851c-90fc824baaa9	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600005	1	2	6	202607240004	\N	\N	\N	\N	29	Y	178	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 11:28:31	\N	2026-07-24 11:40:57	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-26 16:02:18	2026-07-26 16:02:18	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1214553152283261631225429301061963063628	9eb13729-8247-4554-8d69-b9b1e7ec53a8	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600001	1	1	1	202607240000	\N	\N	\N	\N	18	Y	175	cm	65	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 10:38:29	\N	2026-07-24 10:43:36	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-26 16:01:50	2026-07-26 16:01:50	POSTIVEDUBIOUS	0	\N	\N	窦性心动过缓伴不齐 \r\nV1呈QS型	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	55	81	141	102	443	427	66	91	63	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2439560438191424472425595557612206707129	ebe90a4b-27f3-49a2-acac-8a802b932992	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026081700001	1	1	1	202410300000	\N	\N	\N	\N	66	Y	173	cm	78	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2024-10-30 11:58:16	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-08-17 17:05:55	2026-08-17 17:05:55	POSTIVE	0	\N	\N	窦性心律 \r\n一度房室传导阻滞 \r\n完全性右束支阻滞 \r\n怀疑右心室肥厚 \r\n不确定心电轴	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	60	116	212	143	463	463	52	262	23	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.4229600203316396451922395496913104420232	de2d8b6e-e569-470f-a99c-4656d480edfd	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600008	1	1	1	202607240007	\N	\N	\N	\N	19	Y	180	cm	74	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 12:08:20	\N	2026-07-24 12:13:25	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-26 16:02:36	2026-07-26 16:02:36	POSTIVE	0	\N	\N	窦性心动过缓 \r\n左心室高电压 \r\nT波低平(V3,V4)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	53	84	142	103	448	421	76	77	67	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3638525522343180957331516946701694769085	1ac0afa8-5238-487c-966d-add787c4523e	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600010	1	1	1	202607240009	\N	\N	\N	\N	17	Y	180	cm	75	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 12:35:55	\N	2026-07-24 12:41:00	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-26 16:02:50	2026-07-26 16:02:50	POSTIVE	0	\N	\N	窦性心动过缓伴不齐 \r\n完全性右束支阻滞 \r\n轻度ST段抬高(II,III,aVF,V4,V5)	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	54	107	172	114	424	404	71	94	76	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3490502755165839389130998783531907221628	7d30999b-496c-41f4-8f5a-a403a7452f8d	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600011	1	1	1	202607240010	\N	\N	\N	\N	21	Y	178	cm	76	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 12:46:50	\N	2026-07-24 12:51:56	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-26 16:02:54	2026-07-26 16:02:54	NORMAL	0	\N	\N	窦性心动过缓	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	57	103	142	100	425	415	77	78	69	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2721896385328238958023345118112229342441	e247b094-d18b-45fe-ae55-a0bbc1df7dae	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600014	1	2	6	202607240013	\N	\N	\N	\N	16	Y	178	cm	56	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 13:19:00	\N	2026-07-24 13:31:23	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-26 16:03:17	2026-07-26 16:03:17	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1300053472267408401331966265611081127586	5460c054-461f-4ac7-a035-0b8f0a3e6331	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600013	1	1	1	202607240012	\N	\N	\N	\N	16	Y	178	cm	56	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 13:10:55	\N	2026-07-24 13:16:03	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-26 16:03:08	2026-07-26 16:03:08	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	65	71	145	101	399	415	81	91	76	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.2048882232301578848024442465311494378844	d469031b-f8c4-45a9-985e-85c6a151890e	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600009	1	2	6	202607240008	\N	\N	\N	\N	19	Y	180	cm	74	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 12:17:03	\N	2026-07-24 12:29:19	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-26 16:02:46	2026-07-26 16:02:46	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1837122776354781058724372452991638819997	e53a3a8f-85d3-415c-bb88-cc2c80d7c4c6	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072600012	1	2	6	202607240011	\N	\N	\N	\N	21	Y	178	cm	76	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-07-24 12:54:35	\N	2026-07-24 13:06:52	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-07-26 16:03:04	2026-07-26 16:03:04	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	\N	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1331023845401042667521930869591569121047	ab22a101-c45d-4ac1-a5d8-96a9d83ad4a1	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026060800001	1	1	1	202511170000	\N	\N	\N	\N	55	Y	166	cm	71	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	3	\N	\N	\N	\N	\N	\N	\N	\N	1	2025-11-17 07:29:48	\N	2026-08-11 15:53:10	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-06-08 14:50:30	2026-06-08 14:50:30	POSTIVE	0	\N	\N	窦性心律 \r\nPtfV1增大 \r\n异常q波(V1) \r\n室性期前收缩二联律 \r\n右心房肥大 \r\n显著心电轴右偏	\N	\N	NONCONSULT	\N	\N	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	83	102	144	96	364	429	61	132	41	180	1831	1047	1186	1.3.6.1.4.1.34556.1.4032765908406115163530518172913910317425	d7e9bc5c-a100-4422-87b4-5afe59b41405	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072800004	1	1	1	202607280002	\N	\N	\N	\N	47	Y	158	cm	51	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	00012897470	\N	\N	\N	\N	9	\N	\N	1	2026-07-28 11:04:00	\N	2026-07-28 16:19:32	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-28 15:56:21	2026-07-28 15:56:21	POSTIVE	0	\N	\N	交界性逸搏心律 \r\n异常Q波(V1,V2) \r\nr波递增不良(V3) \r\n前间壁心肌梗死 \r\n轻度ST段抬高(V2) \r\nT波倒置(I,II,aVL,V5,V6)	\N	\N	NONCONSULT	\N	EXPORTED	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	58	12	14	108	417	411	-90	24	194	1633	2834	773	790	1.3.6.1.4.1.34556.1.1337944370360882209425569832104140214095	e9ac88dc-091c-4a4c-a960-89c2e7293c09	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026081200001	1	1	1	202604160000	\N	\N	\N	\N	52	Y	155	cm	55	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-16 11:50:18	\N	2026-04-16 11:55:30	\N	\N	3	\N	\N	\N	\N	\N	ECG	2026-08-12 10:32:19	2026-08-12 10:32:19	NORMAL	0	\N	\N	窦性心律\r\n***正常心电图***	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	83	113	172	89	376	444	70	73	64	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.3394037758113593805422867565881730645056	7103ae99-2564-4d8d-8c74-40daa34b2131	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026081200002	1	2	6	202604160001	\N	\N	\N	\N	52	Y	155	cm	55	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	\N	\N	\N	\N	\N	\N	\N	\N	1	2026-04-16 12:00:44	\N	2026-04-16 12:15:36	\N	\N	2	\N	\N	\N	\N	\N	ECG	2026-08-12 10:32:30	2026-08-12 10:32:30	UNKNOWN	0	\N	\N	\N	\N	\N	NONCONSULT	\N	EXPORTED	UNCHANGED	UNCHANGED	\N	UNDELIVERIED	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	1.3.6.1.4.1.34556.1.1108586899236337606730458030822790209676	de15fc25-5553-49bf-bb52-8ef60c2303fb	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\N	2026072800003	1	1	1	202607280001	\N	\N	\N	\N	47	Y	158	cm	51	kg	\N	\N	mmHg	\N	\N	\N	\N	\N	\N	2	00012897470	\N	\N	\N	\N	9	\N	\N	1	2026-07-28 10:13:17	\N	2026-07-28 16:08:12	ECG	\N	3	\N	\N	\N	\N	\N	ECG	2026-07-28 15:56:17	2026-07-28 15:56:17	POSTIVE	0	\N	\N	非窦性心动过缓 \r\n短PR间期 \r\n不完全性左束支阻滞 \r\n异常Q波(V1,V2) \r\nr波递增不良(V3) \r\n前间壁心肌梗死 \r\n中度ST段压低(V4) \r\nT波改变(I,II,aVF,V4,V5,V6)	\N	\N	NONCONSULT	\N	EXPORTED	CHANGED	CHANGED	UNSYNCHRONIZED	UNDELIVERIED	56	45	47	110	415	401	265	40	209	1512	2842	769	770	1.3.6.1.4.1.34556.1.4145998103328166999729637871294048036136	9c3b18a5-25cd-4a0b-8322-58d0d8813062	R	0.00	RMB	\N	\N	\N	AUTO	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N	\N
\.


--
-- Data for Name: exam_master_item_data; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_master_item_data (serial_no, exam_id, media, path, data_type, guid) FROM stdin;
1	200012300001	1	/DemoData/20130926_095447_386_{ED8069C4-739B-4F3E-8634-C394CD5A192E}.dat	DAT	11d5ff2b-a401-4088-9f97-dcdcadc30857
2	200012300001	1	/DemoData/20130926_095447_386_{ED8069C4-739B-4F3E-8634-C394CD5A192E}.xml	XML	11d5ff2b-a401-4088-9f97-dcdcadc30857
3	200012300002	1	/DemoData/20130926_095116_028_{44E61B98-1075-49F8-86BA-3E019545B8B9}.dat	DAT	d136cda5-5e1d-4cb3-a96b-09cda981c8fb
4	200012300002	1	/DemoData/20130926_095116_028_{44E61B98-1075-49F8-86BA-3E019545B8B9}.xml	XML	d136cda5-5e1d-4cb3-a96b-09cda981c8fb
5	200012300003	1	/DemoData/20130926_095636_589_{3119B209-2E75-46D2-B194-83847ACE9726}.dat	DAT	88249c25-a1f6-44cd-8016-f04372ad7e93
6	200012300003	1	/DemoData/20130926_095636_589_{3119B209-2E75-46D2-B194-83847ACE9726}.xml	XML	88249c25-a1f6-44cd-8016-f04372ad7e93
7	200012300004	1	/DemoData/20130926_095749_432_{32CA4D83-EF82-40B9-B0CA-1B592879D4F8}.dat	DAT	ef95e5ad-0d85-4c57-a5ed-a9ca876c7b55
8	200012300004	1	/DemoData/20130926_095749_432_{32CA4D83-EF82-40B9-B0CA-1B592879D4F8}.xml	XML	ef95e5ad-0d85-4c57-a5ed-a9ca876c7b55
9	200012300005	1	/DemoData/20130926_175038_333_{07EDB545-CAC9-4992-A885-214C294BB8E5}.dat	DAT	d136cda5-5e1d-4cb3-a96b-09cda981c8ff
10	200012300005	1	/DemoData/20130926_175038_333_{07EDB545-CAC9-4992-A885-214C294BB8E5}.xml	XML	d136cda5-5e1d-4cb3-a96b-09cda981c8ff
11	200012300006	1	/DemoData/20130926_165652_745_{5509B1E7-4C76-4326-9075-460A907FCD6F}.dat	DAT	ef95e5ad-0d85-4c57-a5ed-a9ca876c7b56
12	200012300006	1	/DemoData/20130926_165652_745_{5509B1E7-4C76-4326-9075-460A907FCD6F}.xml	XML	ef95e5ad-0d85-4c57-a5ed-a9ca876c7b56
13	200012300007	1	/DemoData/20180726_053340_633_{E573E1FA-D7F8-4E69-82DB-1C21D70F6E45}.arc	ARC	82d8ed02-ee86-4642-b086-c9115fd7077e
14	200012300007	1	/DemoData/20180726_053340_633_{E573E1FA-D7F8-4E69-82DB-1C21D70F6E45}.xml	XML	82d8ed02-ee86-4642-b086-c9115fd7077e
1073	2026051500494	1	/2026/05/15/20260515_051950_789_{A5004D5F-8322-4AF0-A79B-E4AA8BC5E3C5}.xml	XML	ee37cefb-bd1e-4081-96b9-51712ed23586
1074	2026051500494	1	/2026/05/15/20260515_051950_789_{A5004D5F-8322-4AF0-A79B-E4AA8BC5E3C5}.dat	DAT	ee37cefb-bd1e-4081-96b9-51712ed23586
1075	2026051500495	1	/2026/05/15/20260515_051950_875_{9626BB60-AE7F-4EDF-BCA7-702FE2DEF56D}.xml	XML	dcb6fadb-b944-46bb-99d9-b1b416664185
1076	2026051500495	1	/2026/05/15/20260515_051950_875_{9626BB60-AE7F-4EDF-BCA7-702FE2DEF56D}.dat	DAT	dcb6fadb-b944-46bb-99d9-b1b416664185
1077	2026051500496	1	/2026/05/15/20260515_051955_293_{C0CA68AF-3D3A-4771-AA18-58FA8A1B9901}.xml	XML	9f27e066-3c5d-4cbc-98a9-b668df9b879d
1078	2026051500496	1	/2026/05/15/20260515_051955_293_{C0CA68AF-3D3A-4771-AA18-58FA8A1B9901}.dat	DAT	9f27e066-3c5d-4cbc-98a9-b668df9b879d
1079	2026051500497	1	/2026/05/15/20260515_051959_480_{3D408558-CA18-4CE0-9C1F-289916F8B612}.xml	XML	eb9428a1-11c2-4967-8b75-7fd9fb92d217
1080	2026051500497	1	/2026/05/15/20260515_051959_480_{3D408558-CA18-4CE0-9C1F-289916F8B612}.dat	DAT	eb9428a1-11c2-4967-8b75-7fd9fb92d217
1081	2026051500498	1	/2026/05/15/20260515_052011_512_{45214553-E1D3-459B-9A7B-7E56F9053421}.xml	XML	6339419e-768e-4394-b429-6800a9532701
1082	2026051500498	1	/2026/05/15/20260515_052011_512_{45214553-E1D3-459B-9A7B-7E56F9053421}.dat	DAT	6339419e-768e-4394-b429-6800a9532701
1083	2026051500499	1	/2026/05/15/20260515_052021_111_{A643D9F7-373D-4C95-9A3B-DEFF53915319}.xml	XML	c0080133-e55a-4a7d-a99f-5a1500a1b5d4
1084	2026051500499	1	/2026/05/15/20260515_052021_111_{A643D9F7-373D-4C95-9A3B-DEFF53915319}.dat	DAT	c0080133-e55a-4a7d-a99f-5a1500a1b5d4
1085	2026051500500	1	/2026/05/15/20260515_052025_325_{233E0453-9F65-4BE5-8978-180CE6CD20B8}.xml	XML	902c6492-f420-464a-9316-66b1ebd1e7d1
1086	2026051500500	1	/2026/05/15/20260515_052025_325_{233E0453-9F65-4BE5-8978-180CE6CD20B8}.dat	DAT	902c6492-f420-464a-9316-66b1ebd1e7d1
1087	2026051500501	1	/2026/05/15/20260515_052035_877_{5382A717-EAE1-415C-BA6D-D8BDB75B4867}.xml	XML	799de402-a28f-4eb5-beb6-0cdfebe81821
1088	2026051500501	1	/2026/05/15/20260515_052035_877_{5382A717-EAE1-415C-BA6D-D8BDB75B4867}.dat	DAT	799de402-a28f-4eb5-beb6-0cdfebe81821
1089	2026051500502	1	/2026/05/15/20260515_052040_338_{D1458C08-4926-4BEA-9E2E-8A2ACB5BE2D9}.xml	XML	b42f4fd2-7959-468a-ba3d-9b172f520a19
1090	2026051500502	1	/2026/05/15/20260515_052040_338_{D1458C08-4926-4BEA-9E2E-8A2ACB5BE2D9}.dat	DAT	b42f4fd2-7959-468a-ba3d-9b172f520a19
1091	2026051500503	1	/2026/05/15/20260515_052050_908_{9B4BB744-D1E8-4B85-A633-96A7C4D1A65E}.xml	XML	780a692d-8c36-4712-b411-15c44058bd13
1092	2026051500503	1	/2026/05/15/20260515_052050_908_{9B4BB744-D1E8-4B85-A633-96A7C4D1A65E}.dat	DAT	780a692d-8c36-4712-b411-15c44058bd13
1093	2026051500504	1	/2026/05/15/20260515_052054_912_{39E2CF7B-2518-453C-BED4-0A44EADA5B55}.xml	XML	2055f63c-07b3-4a10-8893-832affccd834
1094	2026051500504	1	/2026/05/15/20260515_052054_912_{39E2CF7B-2518-453C-BED4-0A44EADA5B55}.dat	DAT	2055f63c-07b3-4a10-8893-832affccd834
1095	2026051500505	1	/2026/05/15/20260515_052104_802_{D1DF79AE-AA84-4857-9827-FD41E9C1BCAC}.xml	XML	5502923a-0628-4e55-9f84-8c0bc1ff687b
1096	2026051500505	1	/2026/05/15/20260515_052104_802_{D1DF79AE-AA84-4857-9827-FD41E9C1BCAC}.dat	DAT	5502923a-0628-4e55-9f84-8c0bc1ff687b
1097	2026051500506	1	/2026/05/15/20260515_052108_818_{1BA96CC9-BFFD-4C97-BE1D-4A113AD886A0}.xml	XML	2778ddc9-9c05-46cd-bcfa-640f440e533e
1098	2026051500506	1	/2026/05/15/20260515_052108_818_{1BA96CC9-BFFD-4C97-BE1D-4A113AD886A0}.dat	DAT	2778ddc9-9c05-46cd-bcfa-640f440e533e
1099	2026051500507	1	/2026/05/15/20260515_052118_836_{A2ED66C5-EEB7-47E7-A01C-9CFD73586832}.xml	XML	7882878b-b2ff-406a-b95e-e7d085391478
1100	2026051500507	1	/2026/05/15/20260515_052118_836_{A2ED66C5-EEB7-47E7-A01C-9CFD73586832}.dat	DAT	7882878b-b2ff-406a-b95e-e7d085391478
1101	2026051500508	1	/2026/05/15/20260515_052122_464_{F81FB8D0-7B55-44FF-A56A-263E47F25C36}.xml	XML	ba3cbd21-b2aa-440d-aae1-51b7df5973b5
1102	2026051500508	1	/2026/05/15/20260515_052122_464_{F81FB8D0-7B55-44FF-A56A-263E47F25C36}.dat	DAT	ba3cbd21-b2aa-440d-aae1-51b7df5973b5
1103	2026051500509	1	/2026/05/15/20260515_052132_975_{D1BBF97C-E8EE-402F-9BA3-45222D713D09}.xml	XML	f33dd60b-d3ac-4fa2-b652-bcbc4f5a4d1c
1104	2026051500509	1	/2026/05/15/20260515_052132_975_{D1BBF97C-E8EE-402F-9BA3-45222D713D09}.dat	DAT	f33dd60b-d3ac-4fa2-b652-bcbc4f5a4d1c
1105	2026051500510	1	/2026/05/15/20260515_052136_814_{B1E66227-BE08-4288-8486-40E80311EE4E}.xml	XML	c3678f05-f00f-4aba-96fa-57c24d9b18d4
1106	2026051500510	1	/2026/05/15/20260515_052136_814_{B1E66227-BE08-4288-8486-40E80311EE4E}.dat	DAT	c3678f05-f00f-4aba-96fa-57c24d9b18d4
1107	2026051500511	1	/2026/05/15/20260515_052140_642_{1A1FDC9C-1B0E-417E-A67F-0AB8D709A49E}.xml	XML	49fddcb1-e9c0-4d4d-9d03-bf3dc5075733
1108	2026051500511	1	/2026/05/15/20260515_052140_642_{1A1FDC9C-1B0E-417E-A67F-0AB8D709A49E}.dat	DAT	49fddcb1-e9c0-4d4d-9d03-bf3dc5075733
1109	2026051500512	1	/2026/05/15/20260515_052150_842_{81973877-06B1-4641-8A1D-A924649DB8D4}.xml	XML	ecfe20c2-d1b7-469f-95ec-f302610c672d
1110	2026051500512	1	/2026/05/15/20260515_052150_842_{81973877-06B1-4641-8A1D-A924649DB8D4}.dat	DAT	ecfe20c2-d1b7-469f-95ec-f302610c672d
1111	2026051500513	1	/2026/05/15/20260515_052154_741_{38FB9D19-1F53-4D72-9418-336342F70316}.xml	XML	24e40c03-cea4-48cc-bb07-c27540deec22
1112	2026051500513	1	/2026/05/15/20260515_052154_741_{38FB9D19-1F53-4D72-9418-336342F70316}.dat	DAT	24e40c03-cea4-48cc-bb07-c27540deec22
1113	2026051500514	1	/2026/05/15/20260515_052204_364_{A038CA79-98DF-4AE5-A2AA-0F496A988072}.xml	XML	e28d58d6-2a2b-41f6-b9df-a370abb5aec9
1114	2026051500514	1	/2026/05/15/20260515_052204_364_{A038CA79-98DF-4AE5-A2AA-0F496A988072}.dat	DAT	e28d58d6-2a2b-41f6-b9df-a370abb5aec9
1115	2026051500515	1	/2026/05/15/20260515_052208_323_{74375938-8BF1-4066-AA08-79B7BE915F94}.xml	XML	328cf4a2-68b5-4b67-b7fb-737eb6344aba
1116	2026051500515	1	/2026/05/15/20260515_052208_323_{74375938-8BF1-4066-AA08-79B7BE915F94}.dat	DAT	328cf4a2-68b5-4b67-b7fb-737eb6344aba
1117	2026051500516	1	/2026/05/15/20260515_052212_456_{5FA1C3F7-8EF4-4EB4-A836-6C89044D3FE2}.xml	XML	c2b20135-9962-4452-a094-b895eaea307b
1118	2026051500516	1	/2026/05/15/20260515_052212_456_{5FA1C3F7-8EF4-4EB4-A836-6C89044D3FE2}.dat	DAT	c2b20135-9962-4452-a094-b895eaea307b
1119	2026051500517	1	/2026/05/15/20260515_052222_211_{E82002D1-C7A3-40C0-8C4F-FDA5F83BA43D}.xml	XML	6a24700b-73dd-4e78-b292-1d4391716c7a
1120	2026051500517	1	/2026/05/15/20260515_052222_211_{E82002D1-C7A3-40C0-8C4F-FDA5F83BA43D}.dat	DAT	6a24700b-73dd-4e78-b292-1d4391716c7a
1121	2026051500518	1	/2026/05/15/20260515_052226_382_{B886B6DF-AA7C-48C3-AF35-54338FFD4058}.xml	XML	3539b281-0c2c-4f7c-8399-71f214a25874
1122	2026051500518	1	/2026/05/15/20260515_052226_382_{B886B6DF-AA7C-48C3-AF35-54338FFD4058}.dat	DAT	3539b281-0c2c-4f7c-8399-71f214a25874
1123	2026051500519	1	/2026/05/15/20260515_052230_651_{BB0508CA-6AFD-4376-B01D-58662AC3DEAB}.xml	XML	8be7e1bc-dcb1-4808-b8e4-899d7ca85a20
1124	2026051500519	1	/2026/05/15/20260515_052230_651_{BB0508CA-6AFD-4376-B01D-58662AC3DEAB}.dat	DAT	8be7e1bc-dcb1-4808-b8e4-899d7ca85a20
1125	2026051500520	1	/2026/05/15/20260515_052240_784_{98A33235-D5A6-4C1C-8DE1-6D3C013BD461}.xml	XML	04055dc0-285a-4f0e-bc18-2183fe3b71f7
1126	2026051500520	1	/2026/05/15/20260515_052240_784_{98A33235-D5A6-4C1C-8DE1-6D3C013BD461}.dat	DAT	04055dc0-285a-4f0e-bc18-2183fe3b71f7
1127	2026051500521	1	/2026/05/15/20260515_052244_737_{E0C46344-7DE2-410F-8989-0FD91FBC8C7B}.xml	XML	e33237a6-bab5-43c8-b7bd-47d1184ecad1
1128	2026051500521	1	/2026/05/15/20260515_052244_737_{E0C46344-7DE2-410F-8989-0FD91FBC8C7B}.dat	DAT	e33237a6-bab5-43c8-b7bd-47d1184ecad1
1129	2026051500522	1	/2026/05/15/20260515_052255_563_{A60875D6-3DA6-4991-817D-3276F9C5D944}.xml	XML	b66fca87-f0e9-4162-81ec-ebd4657c10ad
1130	2026051500522	1	/2026/05/15/20260515_052255_563_{A60875D6-3DA6-4991-817D-3276F9C5D944}.dat	DAT	b66fca87-f0e9-4162-81ec-ebd4657c10ad
1131	2026051500523	1	/2026/05/15/20260515_052259_387_{BB099BEF-BAA0-470D-8114-234CAA34A723}.xml	XML	ef86be13-b79a-4639-b0e6-8e385ca53c44
1132	2026051500523	1	/2026/05/15/20260515_052259_387_{BB099BEF-BAA0-470D-8114-234CAA34A723}.dat	DAT	ef86be13-b79a-4639-b0e6-8e385ca53c44
1133	2026051500524	1	/2026/05/15/20260515_052309_139_{77E4C811-E000-494C-B8BC-9594F6018542}.xml	XML	f647d486-1b42-491e-9ace-567e645842b3
1134	2026051500524	1	/2026/05/15/20260515_052309_139_{77E4C811-E000-494C-B8BC-9594F6018542}.dat	DAT	f647d486-1b42-491e-9ace-567e645842b3
1135	2026051500525	1	/2026/05/15/20260515_052313_011_{74B0D435-D03E-4203-8F9E-EFD01F7A97E2}.xml	XML	9e273d52-ab82-4a77-ae42-b69d77a6d702
1136	2026051500525	1	/2026/05/15/20260515_052313_011_{74B0D435-D03E-4203-8F9E-EFD01F7A97E2}.dat	DAT	9e273d52-ab82-4a77-ae42-b69d77a6d702
1137	2026051500526	1	/2026/05/15/20260515_052323_515_{8AD56EC5-6074-4AC9-A000-21C1F270A12F}.xml	XML	eea8c4e5-2189-40bb-80bc-cfcf054551a4
1138	2026051500526	1	/2026/05/15/20260515_052323_515_{8AD56EC5-6074-4AC9-A000-21C1F270A12F}.dat	DAT	eea8c4e5-2189-40bb-80bc-cfcf054551a4
1139	2026051500527	1	/2026/05/15/20260515_052327_604_{F138CD39-C356-4233-A6EF-2DCA2FC925C5}.xml	XML	e8a38a74-ccb1-4e31-a052-853d86e98337
1140	2026051500527	1	/2026/05/15/20260515_052327_604_{F138CD39-C356-4233-A6EF-2DCA2FC925C5}.dat	DAT	e8a38a74-ccb1-4e31-a052-853d86e98337
1141	2026051500528	1	/2026/05/15/20260515_052337_568_{0D098023-8FB2-4D68-BB01-3D515D6895DB}.xml	XML	779762b0-cb78-40af-ad3b-15cdd541de99
1142	2026051500528	1	/2026/05/15/20260515_052337_568_{0D098023-8FB2-4D68-BB01-3D515D6895DB}.dat	DAT	779762b0-cb78-40af-ad3b-15cdd541de99
1143	2026051500529	1	/2026/05/15/20260515_052341_687_{ADB020E3-D61F-4AF4-B5C6-1FA85295FCDE}.xml	XML	ea0b9dbb-21bc-4bf4-821b-7d57416c1556
1144	2026051500529	1	/2026/05/15/20260515_052341_687_{ADB020E3-D61F-4AF4-B5C6-1FA85295FCDE}.dat	DAT	ea0b9dbb-21bc-4bf4-821b-7d57416c1556
1145	2026051500530	1	/2026/05/15/20260515_052351_501_{85712C33-CA62-46D0-8A0B-9C03E6F9BE4D}.xml	XML	dbd1a9c1-a64c-47de-ac84-836e746ebbbc
1146	2026051500530	1	/2026/05/15/20260515_052351_501_{85712C33-CA62-46D0-8A0B-9C03E6F9BE4D}.dat	DAT	dbd1a9c1-a64c-47de-ac84-836e746ebbbc
1147	2026051500531	1	/2026/05/15/20260515_052355_448_{EA996A9C-165A-49CA-8766-CDCCF7655B79}.xml	XML	06bd3d6d-36b8-4335-a262-cad65f39a7c9
1148	2026051500531	1	/2026/05/15/20260515_052355_448_{EA996A9C-165A-49CA-8766-CDCCF7655B79}.dat	DAT	06bd3d6d-36b8-4335-a262-cad65f39a7c9
1149	2026051500532	1	/2026/05/15/20260515_052405_479_{2AD036F6-0CD3-4A33-9893-BD19427471B3}.xml	XML	47bae040-ad5c-46ad-a981-f32a53608805
1150	2026051500532	1	/2026/05/15/20260515_052405_479_{2AD036F6-0CD3-4A33-9893-BD19427471B3}.dat	DAT	47bae040-ad5c-46ad-a981-f32a53608805
1151	2026051500533	1	/2026/05/15/20260515_052409_691_{1FD95230-4D25-4072-8A59-8AB95D3DC413}.xml	XML	529c1f87-6352-4d60-8e04-dcab55adbb10
1152	2026051500533	1	/2026/05/15/20260515_052409_691_{1FD95230-4D25-4072-8A59-8AB95D3DC413}.dat	DAT	529c1f87-6352-4d60-8e04-dcab55adbb10
1153	2026051500534	1	/2026/05/15/20260515_052414_228_{9BD2BB3F-7F3A-4CF1-B427-01CDBB632906}.xml	XML	f05dfd7a-6cab-4e22-931f-66bd841c940a
1155	2026051500535	1	/2026/05/15/20260515_052417_860_{9E2D35A2-EDB8-402D-957E-91BEE2C54798}.xml	XML	09cf6823-47bc-4b75-a048-884054cfd0d7
1157	2026051500536	1	/2026/05/15/20260515_052422_128_{27C334FC-3C64-4263-9A6D-1AFA5295110C}.xml	XML	f089ec47-2b60-4beb-b607-d68e59d65ce2
1158	2026051500536	1	/2026/05/15/20260515_052422_128_{27C334FC-3C64-4263-9A6D-1AFA5295110C}.dat	DAT	f089ec47-2b60-4beb-b607-d68e59d65ce2
1159	2026051500537	1	/2026/05/15/20260515_052432_318_{16350A4A-64FE-4819-8B9E-4E47DA8C8C8D}.xml	XML	fea27a5d-21e6-4a98-b4b3-969090bc2686
1160	2026051500537	1	/2026/05/15/20260515_052432_318_{16350A4A-64FE-4819-8B9E-4E47DA8C8C8D}.dat	DAT	fea27a5d-21e6-4a98-b4b3-969090bc2686
1161	2026051500538	1	/2026/05/15/20260515_052436_210_{55D0DB5A-98AC-4576-AA1C-A5E329FC29EA}.xml	XML	4709e747-ccee-409c-8364-33f67c858d76
1162	2026051500538	1	/2026/05/15/20260515_052436_210_{55D0DB5A-98AC-4576-AA1C-A5E329FC29EA}.dat	DAT	4709e747-ccee-409c-8364-33f67c858d76
1163	2026051500539	1	/2026/05/15/20260515_052445_890_{273499CC-C00E-4E3E-B72D-546E34944CD2}.xml	XML	27f6f8d7-7f41-40b9-af47-d1039dfc8ff7
1164	2026051500539	1	/2026/05/15/20260515_052445_890_{273499CC-C00E-4E3E-B72D-546E34944CD2}.dat	DAT	27f6f8d7-7f41-40b9-af47-d1039dfc8ff7
1165	2026051500540	1	/2026/05/15/20260515_052449_874_{0CF1C094-95DE-46FA-9E0E-0584565171FE}.xml	XML	d2fb6984-f7dd-452c-ad7a-78175829b656
1166	2026051500540	1	/2026/05/15/20260515_052449_874_{0CF1C094-95DE-46FA-9E0E-0584565171FE}.dat	DAT	d2fb6984-f7dd-452c-ad7a-78175829b656
1167	2026051500541	1	/2026/05/15/20260515_052453_635_{5D3BB032-3F51-4A6C-A8CE-10F285174CFA}.xml	XML	82e3d78b-be77-4697-a7d5-30b70d56d5b3
1168	2026051500541	1	/2026/05/15/20260515_052453_635_{5D3BB032-3F51-4A6C-A8CE-10F285174CFA}.dat	DAT	82e3d78b-be77-4697-a7d5-30b70d56d5b3
1169	2026051500542	1	/2026/05/15/20260515_052503_707_{E3186A33-6ED3-4F50-B541-1ED66F66FF86}.xml	XML	fff11ce0-b19f-4d2a-a099-fafbb84ba869
1170	2026051500542	1	/2026/05/15/20260515_052503_707_{E3186A33-6ED3-4F50-B541-1ED66F66FF86}.dat	DAT	fff11ce0-b19f-4d2a-a099-fafbb84ba869
1171	2026051500543	1	/2026/05/15/20260515_052507_460_{BE442405-1715-4DFF-895D-F76087971C78}.xml	XML	c5d250b0-9375-4d5f-a7f2-29b85fb35310
1172	2026051500543	1	/2026/05/15/20260515_052507_460_{BE442405-1715-4DFF-895D-F76087971C78}.dat	DAT	c5d250b0-9375-4d5f-a7f2-29b85fb35310
1173	2026051500544	1	/2026/05/15/20260515_052511_211_{45048AED-CD82-4D17-B691-96E1ECD859EB}.xml	XML	1c6fde22-9ec7-479e-a0bd-4bab55c98f8c
1174	2026051500544	1	/2026/05/15/20260515_052511_211_{45048AED-CD82-4D17-B691-96E1ECD859EB}.dat	DAT	1c6fde22-9ec7-479e-a0bd-4bab55c98f8c
1175	2026051500545	1	/2026/05/15/20260515_052515_493_{C2E450FD-A463-48A9-A7AB-15585B1AA84A}.xml	XML	4ce0e408-8997-4528-be95-f7a6c9ba7bf1
1176	2026051500545	1	/2026/05/15/20260515_052515_493_{C2E450FD-A463-48A9-A7AB-15585B1AA84A}.dat	DAT	4ce0e408-8997-4528-be95-f7a6c9ba7bf1
1177	2026051500546	1	/2026/05/15/20260515_052519_899_{B1400007-A1B6-4B15-84B4-E4FAD3D2551D}.xml	XML	7bd49c9d-e782-408e-848a-f12ba791e475
1179	2026051500547	1	/2026/05/15/20260515_052530_131_{95659B8E-D0F6-455C-93C4-9A92287CDD37}.xml	XML	a39e9cac-7f69-4745-bfd7-53b01bd3d56e
1181	2026051500548	1	/2026/05/15/20260515_052533_860_{8141BCF5-721B-41B1-A5EC-5F11F8D71518}.xml	XML	c49c3c6b-1d76-4ae9-ab8f-e1e31de1a41f
1655	2026072300153	1	/2026/07/23/20260723_080512_091_{5A3EF92C-1013-494A-9129-A5A0A427EC3E}.xml	XML	1fa02df6-dafc-4c04-9335-88e401fdc653
1658	2026072300154	1	/2026/07/23/20260723_080516_465_{A42D934F-37A4-41FB-ACA5-0AEE73336C30}.dat	DAT	6a6a9609-aa0a-4347-a217-9cc67d852ac7
1676	2026072600009	1	/2026/07/26/20260726_040236_697_{82A9AC98-351E-4987-BFC7-EF58D56EB826}.dat	DAT	1a297ff8-e558-4cbf-8b65-cef7ea92f5bd
1677	2026072600010	1	/2026/07/26/20260726_040246_424_{F537C1E3-B4C1-49B9-A65A-AC1A8B20A07B}.xml	XML	e7d0a5ea-0971-4091-97f4-641b5797d063
1678	2026072600010	1	/2026/07/26/20260726_040246_424_{F537C1E3-B4C1-49B9-A65A-AC1A8B20A07B}.dat	DAT	e7d0a5ea-0971-4091-97f4-641b5797d063
1679	2026072600011	1	/2026/07/26/20260726_040250_707_{48D58324-F8CF-4112-8A88-0745CA143E14}.xml	XML	a539d777-679d-4530-a18c-1e786a28f644
1680	2026072600011	1	/2026/07/26/20260726_040250_707_{48D58324-F8CF-4112-8A88-0745CA143E14}.dat	DAT	a539d777-679d-4530-a18c-1e786a28f644
1681	2026072600012	1	/2026/07/26/20260726_040254_595_{56BE9AF2-F794-4E1C-882E-E3FCAE7E6D7B}.xml	XML	76055b11-0a7b-431f-b926-361bea8fe21b
1682	2026072600012	1	/2026/07/26/20260726_040254_595_{56BE9AF2-F794-4E1C-882E-E3FCAE7E6D7B}.dat	DAT	76055b11-0a7b-431f-b926-361bea8fe21b
1683	2026072600013	1	/2026/07/26/20260726_040304_133_{0697DBB5-F5DA-44D1-99CE-CBF4D3E081C2}.xml	XML	8073141e-67a9-4e2e-958c-0f093d81ecb6
1684	2026072600013	1	/2026/07/26/20260726_040304_133_{0697DBB5-F5DA-44D1-99CE-CBF4D3E081C2}.dat	DAT	8073141e-67a9-4e2e-958c-0f093d81ecb6
1685	2026072600014	1	/2026/07/26/20260726_040308_150_{51AD0A22-1C43-4D27-8F0E-B4F084A7641D}.xml	XML	31a0fad0-fad6-4516-a37c-0c39f1b2fe08
1686	2026072600014	1	/2026/07/26/20260726_040308_150_{51AD0A22-1C43-4D27-8F0E-B4F084A7641D}.dat	DAT	31a0fad0-fad6-4516-a37c-0c39f1b2fe08
1691	2026072800003	1	/2026/07/28/20260728_035614_039_{D610F467-C0CD-4E33-96C7-FA2DFE88B204}.xml	XML	ecb24d38-3f3c-4bb6-9c89-fc76ff158c29
1692	2026072800003	1	/2026/07/28/20260728_035614_039_{D610F467-C0CD-4E33-96C7-FA2DFE88B204}.dat	DAT	ecb24d38-3f3c-4bb6-9c89-fc76ff158c29
1693	2026072800004	1	/2026/07/28/20260728_035618_073_{FDA40245-FC40-4F4F-97F3-634657C09AA7}.xml	XML	80324b99-952c-4c4c-9b30-8f84ad1e5701
1694	2026072800004	1	/2026/07/28/20260728_035618_073_{FDA40245-FC40-4F4F-97F3-634657C09AA7}.dat	DAT	80324b99-952c-4c4c-9b30-8f84ad1e5701
1698	2026081200002	1	/2026/08/12/20260812_103220_400_{CE05F7B7-265F-4D4F-812B-3EF60D3BC16F}.dat	DAT	f0502619-06a2-4689-bb55-8bcbb6ad7c46
1700	2026081700001	1	/2026/08/17/20260817_050551_739_{347308B8-2FD0-4130-B3E3-D54B9FA43DC7}.dat	DAT	264b6b83-f5df-4cea-bfd8-d8024c735cf0
1154	2026051500534	1	/2026/05/15/20260515_052414_228_{9BD2BB3F-7F3A-4CF1-B427-01CDBB632906}.dat	DAT	f05dfd7a-6cab-4e22-931f-66bd841c940a
1156	2026051500535	1	/2026/05/15/20260515_052417_860_{9E2D35A2-EDB8-402D-957E-91BEE2C54798}.dat	DAT	09cf6823-47bc-4b75-a048-884054cfd0d7
1178	2026051500546	1	/2026/05/15/20260515_052519_899_{B1400007-A1B6-4B15-84B4-E4FAD3D2551D}.dat	DAT	7bd49c9d-e782-408e-848a-f12ba791e475
1180	2026051500547	1	/2026/05/15/20260515_052530_131_{95659B8E-D0F6-455C-93C4-9A92287CDD37}.dat	DAT	a39e9cac-7f69-4745-bfd7-53b01bd3d56e
1182	2026051500548	1	/2026/05/15/20260515_052533_860_{8141BCF5-721B-41B1-A5EC-5F11F8D71518}.dat	DAT	c49c3c6b-1d76-4ae9-ab8f-e1e31de1a41f
1183	2026051500549	1	/2026/05/15/20260515_052543_428_{22CBFAF8-73E2-4A79-AC53-69AAB35BE0D0}.xml	XML	89a944aa-258b-4bf6-9c66-ac8af2eed9d6
1184	2026051500549	1	/2026/05/15/20260515_052543_428_{22CBFAF8-73E2-4A79-AC53-69AAB35BE0D0}.dat	DAT	89a944aa-258b-4bf6-9c66-ac8af2eed9d6
1185	2026051500550	1	/2026/05/15/20260515_052547_502_{EC6BD40A-296E-4D22-9407-1C6ACCFD26F2}.xml	XML	8f3f3cb3-7e0d-48e4-9580-f5a340635283
1186	2026051500550	1	/2026/05/15/20260515_052547_502_{EC6BD40A-296E-4D22-9407-1C6ACCFD26F2}.dat	DAT	8f3f3cb3-7e0d-48e4-9580-f5a340635283
1187	2026051500551	1	/2026/05/15/20260515_052551_345_{C63B8621-6D1D-4F12-8ACB-F37EE7E5A064}.xml	XML	28aba6d1-8de0-4692-b8a1-3e16ee8ac484
1188	2026051500551	1	/2026/05/15/20260515_052551_345_{C63B8621-6D1D-4F12-8ACB-F37EE7E5A064}.dat	DAT	28aba6d1-8de0-4692-b8a1-3e16ee8ac484
1189	2026051500552	1	/2026/05/15/20260515_052554_899_{A7C29949-FA88-4E7D-8EB1-82682A53EE96}.xml	XML	c3ebd0ba-90b6-42a4-8cb5-bfd207de6ed6
1190	2026051500552	1	/2026/05/15/20260515_052554_899_{A7C29949-FA88-4E7D-8EB1-82682A53EE96}.dat	DAT	c3ebd0ba-90b6-42a4-8cb5-bfd207de6ed6
1191	2026051500553	1	/2026/05/15/20260515_052604_840_{F614A221-DB0A-45EE-B37E-65405D900330}.xml	XML	d9ac966a-8310-4b29-aa7f-9a9a1662a864
1192	2026051500553	1	/2026/05/15/20260515_052604_840_{F614A221-DB0A-45EE-B37E-65405D900330}.dat	DAT	d9ac966a-8310-4b29-aa7f-9a9a1662a864
1193	2026051500554	1	/2026/05/15/20260515_052608_492_{6394D587-2524-4819-905C-283D549408ED}.xml	XML	8b7c0e06-477b-4cc8-a765-8f0ec8bf91bd
1194	2026051500554	1	/2026/05/15/20260515_052608_492_{6394D587-2524-4819-905C-283D549408ED}.dat	DAT	8b7c0e06-477b-4cc8-a765-8f0ec8bf91bd
1195	2026051500555	1	/2026/05/15/20260515_052612_217_{F5785DC6-6DC7-4986-AA87-08BC1C1DDB55}.xml	XML	bf464c7e-177a-4313-ade1-3964b3e9a016
1196	2026051500555	1	/2026/05/15/20260515_052612_217_{F5785DC6-6DC7-4986-AA87-08BC1C1DDB55}.dat	DAT	bf464c7e-177a-4313-ade1-3964b3e9a016
1197	2026051500556	1	/2026/05/15/20260515_052616_217_{867FE68B-D4AB-4123-BF93-25CA0BBA48F0}.xml	XML	c32b7438-b32b-43d7-8b6c-93b8a44045fb
1198	2026051500556	1	/2026/05/15/20260515_052616_217_{867FE68B-D4AB-4123-BF93-25CA0BBA48F0}.dat	DAT	c32b7438-b32b-43d7-8b6c-93b8a44045fb
1199	2026051500557	1	/2026/05/15/20260515_052626_086_{FE7A4367-D0B4-4FA7-A805-1818C6DCFA67}.xml	XML	beb2f10e-7470-4d1b-8418-8966560db6b3
1200	2026051500557	1	/2026/05/15/20260515_052626_086_{FE7A4367-D0B4-4FA7-A805-1818C6DCFA67}.dat	DAT	beb2f10e-7470-4d1b-8418-8966560db6b3
1201	2026051500558	1	/2026/05/15/20260515_052629_975_{E559FAED-213C-45F5-97D7-87689BBD9910}.xml	XML	1a2492ea-a3a2-4bc9-88b2-b0c8f8a6721d
1202	2026051500558	1	/2026/05/15/20260515_052629_975_{E559FAED-213C-45F5-97D7-87689BBD9910}.dat	DAT	1a2492ea-a3a2-4bc9-88b2-b0c8f8a6721d
1203	2026051500559	1	/2026/05/15/20260515_052640_221_{1FB50E32-8671-4AE6-A116-AD80B726C57B}.xml	XML	23701dc5-be41-4033-9fe8-d7c99376e9db
1204	2026051500559	1	/2026/05/15/20260515_052640_221_{1FB50E32-8671-4AE6-A116-AD80B726C57B}.dat	DAT	23701dc5-be41-4033-9fe8-d7c99376e9db
1205	2026051500560	1	/2026/05/15/20260515_052643_725_{AF73AB00-3533-4E28-9F29-2273FA393A12}.xml	XML	2a84eca0-2f36-4cc7-a218-67fbc83a83b5
1206	2026051500560	1	/2026/05/15/20260515_052643_725_{AF73AB00-3533-4E28-9F29-2273FA393A12}.dat	DAT	2a84eca0-2f36-4cc7-a218-67fbc83a83b5
1207	2026051500561	1	/2026/05/15/20260515_052647_408_{E6CE715F-CCCA-4B51-8F34-73C26502BA66}.xml	XML	cbddc8e9-6b78-4c5c-9174-3a1711f4a7dc
1208	2026051500561	1	/2026/05/15/20260515_052647_408_{E6CE715F-CCCA-4B51-8F34-73C26502BA66}.dat	DAT	cbddc8e9-6b78-4c5c-9174-3a1711f4a7dc
1209	2026051500562	1	/2026/05/15/20260515_052657_673_{E2E47BC8-9FE9-4479-90F0-64C20B34274B}.xml	XML	a64910a9-e722-43a9-a506-430daba7ef02
1210	2026051500562	1	/2026/05/15/20260515_052657_673_{E2E47BC8-9FE9-4479-90F0-64C20B34274B}.dat	DAT	a64910a9-e722-43a9-a506-430daba7ef02
1211	2026051500563	1	/2026/05/15/20260515_052701_617_{B761C742-B2E1-46BE-A342-7257FC9D3C58}.xml	XML	7aeffbe1-a298-460a-95f3-569f3008ab92
1212	2026051500563	1	/2026/05/15/20260515_052701_617_{B761C742-B2E1-46BE-A342-7257FC9D3C58}.dat	DAT	7aeffbe1-a298-460a-95f3-569f3008ab92
1213	2026051500564	1	/2026/05/15/20260515_052711_781_{C5667100-905E-455A-A965-4AAADEBE0609}.xml	XML	c58c5980-088c-4504-bc1d-10c5a88ba397
1214	2026051500564	1	/2026/05/15/20260515_052711_781_{C5667100-905E-455A-A965-4AAADEBE0609}.dat	DAT	c58c5980-088c-4504-bc1d-10c5a88ba397
1215	2026051500565	1	/2026/05/15/20260515_052715_802_{14854262-32B6-4457-BE4F-5BAE3459B35A}.xml	XML	45464efa-73e9-480b-939a-fa7cb4e24384
1216	2026051500565	1	/2026/05/15/20260515_052715_802_{14854262-32B6-4457-BE4F-5BAE3459B35A}.dat	DAT	45464efa-73e9-480b-939a-fa7cb4e24384
1217	2026051500566	1	/2026/05/15/20260515_052719_913_{776E3D80-8F39-4DE3-B1D1-8D988099DDC3}.xml	XML	f1b9690c-669a-46a9-ae1b-3d11abd4bc79
1218	2026051500566	1	/2026/05/15/20260515_052719_913_{776E3D80-8F39-4DE3-B1D1-8D988099DDC3}.dat	DAT	f1b9690c-669a-46a9-ae1b-3d11abd4bc79
1219	2026051500567	1	/2026/05/15/20260515_052724_158_{2B435162-00AA-43F4-B618-80558ADF15B2}.xml	XML	207d86e5-8e19-4b06-a8a5-0c3e8bd790c7
1220	2026051500567	1	/2026/05/15/20260515_052724_158_{2B435162-00AA-43F4-B618-80558ADF15B2}.dat	DAT	207d86e5-8e19-4b06-a8a5-0c3e8bd790c7
1221	2026051500568	1	/2026/05/15/20260515_052734_461_{4ACF8985-6CB4-45F1-AE9D-F731659148ED}.xml	XML	ff68cc6e-1eeb-41fc-884e-266c9fd6eb15
1222	2026051500568	1	/2026/05/15/20260515_052734_461_{4ACF8985-6CB4-45F1-AE9D-F731659148ED}.dat	DAT	ff68cc6e-1eeb-41fc-884e-266c9fd6eb15
1223	2026051500569	1	/2026/05/15/20260515_052738_539_{A2AED1DC-2E92-42F6-94EF-57249AD63044}.xml	XML	a38640dc-9795-4cf7-8f88-eb8e148135f7
1224	2026051500569	1	/2026/05/15/20260515_052738_539_{A2AED1DC-2E92-42F6-94EF-57249AD63044}.dat	DAT	a38640dc-9795-4cf7-8f88-eb8e148135f7
1225	2026051500570	1	/2026/05/15/20260515_052749_856_{D0A7DF0C-7F5C-4DB8-BB8A-E9FF19CBC2DA}.xml	XML	e10df817-4e41-405e-a2ae-079c714ee95d
1226	2026051500570	1	/2026/05/15/20260515_052749_856_{D0A7DF0C-7F5C-4DB8-BB8A-E9FF19CBC2DA}.dat	DAT	e10df817-4e41-405e-a2ae-079c714ee95d
1227	2026051500571	1	/2026/05/15/20260515_052753_525_{94156026-F33D-45C2-865E-5D06A683B66B}.xml	XML	79da2404-b108-45a9-ac0b-5db331934ceb
1228	2026051500571	1	/2026/05/15/20260515_052753_525_{94156026-F33D-45C2-865E-5D06A683B66B}.dat	DAT	79da2404-b108-45a9-ac0b-5db331934ceb
1229	2026051500572	1	/2026/05/15/20260515_052754_914_{DBBA8EEA-087A-4C78-9E72-F697D4EA3A54}.xml	XML	32fa9a2e-1c11-411f-933f-1a14b682b778
1230	2026051500572	1	/2026/05/15/20260515_052754_914_{DBBA8EEA-087A-4C78-9E72-F697D4EA3A54}.dat	DAT	32fa9a2e-1c11-411f-933f-1a14b682b778
1231	2026051500573	1	/2026/05/15/20260515_052805_014_{3FDDA3A0-C243-429E-B666-EB212813A1AD}.xml	XML	8832b536-5bc1-4eb8-82ba-adbf2a867a85
1232	2026051500573	1	/2026/05/15/20260515_052805_014_{3FDDA3A0-C243-429E-B666-EB212813A1AD}.dat	DAT	8832b536-5bc1-4eb8-82ba-adbf2a867a85
1233	2026051500574	1	/2026/05/15/20260515_052808_731_{A0992293-8864-4C4C-BCC4-383DABB4AE0B}.xml	XML	1e493d24-e527-4ed2-89b9-00156da22c80
1234	2026051500574	1	/2026/05/15/20260515_052808_731_{A0992293-8864-4C4C-BCC4-383DABB4AE0B}.dat	DAT	1e493d24-e527-4ed2-89b9-00156da22c80
1235	2026051500575	1	/2026/05/15/20260515_052812_788_{91890371-9C1B-4E98-9F94-336B4371927F}.xml	XML	12f52cae-1205-45fa-a49c-5bf4ce1f9153
1236	2026051500575	1	/2026/05/15/20260515_052812_788_{91890371-9C1B-4E98-9F94-336B4371927F}.dat	DAT	12f52cae-1205-45fa-a49c-5bf4ce1f9153
1237	2026051500576	1	/2026/05/15/20260515_052823_170_{75DC94DF-9D08-4A15-9356-EC9498949F6F}.xml	XML	a36e7f83-bcaa-45aa-bd77-16e89ed3aea8
1238	2026051500576	1	/2026/05/15/20260515_052823_170_{75DC94DF-9D08-4A15-9356-EC9498949F6F}.dat	DAT	a36e7f83-bcaa-45aa-bd77-16e89ed3aea8
1239	2026051500577	1	/2026/05/15/20260515_052827_064_{F745CF3E-1717-4C7C-941F-7F6996E67E40}.xml	XML	c9ff61d6-5c16-46ea-9fad-1cb7a46d245d
1240	2026051500577	1	/2026/05/15/20260515_052827_064_{F745CF3E-1717-4C7C-941F-7F6996E67E40}.dat	DAT	c9ff61d6-5c16-46ea-9fad-1cb7a46d245d
1241	2026051500578	1	/2026/05/15/20260515_052837_299_{533581B6-89DC-45B4-83B2-853039E94E10}.xml	XML	e948b991-e680-4b94-b8f0-4dd36f79dda7
1242	2026051500578	1	/2026/05/15/20260515_052837_299_{533581B6-89DC-45B4-83B2-853039E94E10}.dat	DAT	e948b991-e680-4b94-b8f0-4dd36f79dda7
1243	2026051500579	1	/2026/05/15/20260515_052841_117_{7C688749-845D-4CDD-B958-E80E558A2B2C}.xml	XML	fdba381d-1ef3-4bc3-bc4f-2d7f2d0a16ad
1244	2026051500579	1	/2026/05/15/20260515_052841_117_{7C688749-845D-4CDD-B958-E80E558A2B2C}.dat	DAT	fdba381d-1ef3-4bc3-bc4f-2d7f2d0a16ad
1245	2026051500580	1	/2026/05/15/20260515_052844_976_{3C60827B-5E9D-4D03-8839-1EE231F73DF8}.xml	XML	9b755903-8aac-4c61-b8ed-2e5daca4bb95
1246	2026051500580	1	/2026/05/15/20260515_052844_976_{3C60827B-5E9D-4D03-8839-1EE231F73DF8}.dat	DAT	9b755903-8aac-4c61-b8ed-2e5daca4bb95
1247	2026051500581	1	/2026/05/15/20260515_052855_370_{C7684960-4191-407C-9126-E8CA52FA530E}.xml	XML	a9035e31-c881-498c-88aa-48676f808689
1248	2026051500581	1	/2026/05/15/20260515_052855_370_{C7684960-4191-407C-9126-E8CA52FA530E}.dat	DAT	a9035e31-c881-498c-88aa-48676f808689
1249	2026051500582	1	/2026/05/15/20260515_052859_605_{EA0FCBA9-4E83-44ED-9D48-879CE6EE6038}.xml	XML	202d2aa6-5f22-4f9d-a6b4-0f6426d5330a
1250	2026051500582	1	/2026/05/15/20260515_052859_605_{EA0FCBA9-4E83-44ED-9D48-879CE6EE6038}.dat	DAT	202d2aa6-5f22-4f9d-a6b4-0f6426d5330a
1251	2026051500583	1	/2026/05/15/20260515_052909_206_{C7E1DDC8-1026-4D5C-B29D-690D06A34AF7}.xml	XML	ffae7adb-7cec-4b34-b1ee-cb6249a466ce
1252	2026051500583	1	/2026/05/15/20260515_052909_206_{C7E1DDC8-1026-4D5C-B29D-690D06A34AF7}.dat	DAT	ffae7adb-7cec-4b34-b1ee-cb6249a466ce
1253	2026051500584	1	/2026/05/15/20260515_052913_454_{20EDDA54-58F9-4B54-8DAD-C6AA35BF80DE}.xml	XML	f5dc886a-a99b-4ce2-9689-bdaed9508598
1254	2026051500584	1	/2026/05/15/20260515_052913_454_{20EDDA54-58F9-4B54-8DAD-C6AA35BF80DE}.dat	DAT	f5dc886a-a99b-4ce2-9689-bdaed9508598
1255	2026051500585	1	/2026/05/15/20260515_052917_291_{52818E27-FF5A-4F5A-97CB-DB18C3D1BCE3}.xml	XML	a1336404-03a6-45ee-a918-475a317e3d07
1256	2026051500585	1	/2026/05/15/20260515_052917_291_{52818E27-FF5A-4F5A-97CB-DB18C3D1BCE3}.dat	DAT	a1336404-03a6-45ee-a918-475a317e3d07
1257	2026051500586	1	/2026/05/15/20260515_052921_099_{EBEC9591-F96E-4998-8C3E-C898D2008C63}.xml	XML	21f44a7e-3724-406d-994b-97385b0e0c98
1258	2026051500586	1	/2026/05/15/20260515_052921_099_{EBEC9591-F96E-4998-8C3E-C898D2008C63}.dat	DAT	21f44a7e-3724-406d-994b-97385b0e0c98
1259	2026051500587	1	/2026/05/15/20260515_052931_512_{FABB0E5A-C4CA-4ABF-9035-0C1A7D8411F6}.xml	XML	531c07e9-a597-46fb-8648-6fd93e64c122
1260	2026051500587	1	/2026/05/15/20260515_052931_512_{FABB0E5A-C4CA-4ABF-9035-0C1A7D8411F6}.dat	DAT	531c07e9-a597-46fb-8648-6fd93e64c122
1261	2026051500588	1	/2026/05/15/20260515_052935_558_{05272055-5089-4B50-B324-981B1AFD6F1F}.xml	XML	6a3f6a7e-2db9-4c60-ae5d-74e0ccd5cb3a
1262	2026051500588	1	/2026/05/15/20260515_052935_558_{05272055-5089-4B50-B324-981B1AFD6F1F}.dat	DAT	6a3f6a7e-2db9-4c60-ae5d-74e0ccd5cb3a
1263	2026051500589	1	/2026/05/15/20260515_052946_218_{A1F90174-2137-4285-83FA-0F79903720F4}.xml	XML	a628d134-e008-40b3-bb9c-d6341895ad3d
1264	2026051500589	1	/2026/05/15/20260515_052946_218_{A1F90174-2137-4285-83FA-0F79903720F4}.dat	DAT	a628d134-e008-40b3-bb9c-d6341895ad3d
1265	2026051500590	1	/2026/05/15/20260515_052949_701_{7F65A879-6633-4496-909E-AA5527A965B6}.xml	XML	93ef0830-ae6c-4d0f-b1ab-8c74c9ba695d
1266	2026051500590	1	/2026/05/15/20260515_052949_701_{7F65A879-6633-4496-909E-AA5527A965B6}.dat	DAT	93ef0830-ae6c-4d0f-b1ab-8c74c9ba695d
1267	2026051500591	1	/2026/05/15/20260515_052953_434_{9DB77689-8C01-4F25-8EAF-D0EAEF8655FC}.xml	XML	b61ae296-dc26-44a5-8803-41e48bc839bf
1268	2026051500591	1	/2026/05/15/20260515_052953_434_{9DB77689-8C01-4F25-8EAF-D0EAEF8655FC}.dat	DAT	b61ae296-dc26-44a5-8803-41e48bc839bf
1269	2026051500592	1	/2026/05/15/20260515_053003_314_{65CAB786-E588-4B0D-8E2E-684A00029239}.xml	XML	c4d3b9d4-565c-4704-b7a9-376d8b23b475
1270	2026051500592	1	/2026/05/15/20260515_053003_314_{65CAB786-E588-4B0D-8E2E-684A00029239}.dat	DAT	c4d3b9d4-565c-4704-b7a9-376d8b23b475
1271	2026051500593	1	/2026/05/15/20260515_053007_425_{A071A104-8383-46B7-9383-F107F236FF6C}.xml	XML	b470ef5b-177d-4916-a9de-43d9b473aa15
1272	2026051500593	1	/2026/05/15/20260515_053007_425_{A071A104-8383-46B7-9383-F107F236FF6C}.dat	DAT	b470ef5b-177d-4916-a9de-43d9b473aa15
1273	2026051500594	1	/2026/05/15/20260515_053017_630_{009B0B7C-25AC-495E-B731-3BA8307D1F6C}.xml	XML	449795a0-ae16-4bed-948e-7d0a9678e393
1656	2026072300153	1	/2026/07/23/20260723_080512_091_{5A3EF92C-1013-494A-9129-A5A0A427EC3E}.dat	DAT	1fa02df6-dafc-4c04-9335-88e401fdc653
1657	2026072300154	1	/2026/07/23/20260723_080516_465_{A42D934F-37A4-41FB-ACA5-0AEE73336C30}.xml	XML	6a6a9609-aa0a-4347-a217-9cc67d852ac7
1695	2026081200001	1	/2026/08/12/20260812_103215_633_{1DB5705C-A970-44DA-B796-D83F3FC25CC1}.xml	XML	31bc5a10-1856-4dff-bf05-67a5fa87026a
1696	2026081200001	1	/2026/08/12/20260812_103215_633_{1DB5705C-A970-44DA-B796-D83F3FC25CC1}.dat	DAT	31bc5a10-1856-4dff-bf05-67a5fa87026a
1697	2026081200002	1	/2026/08/12/20260812_103220_400_{CE05F7B7-265F-4D4F-812B-3EF60D3BC16F}.xml	XML	f0502619-06a2-4689-bb55-8bcbb6ad7c46
1699	2026081700001	1	/2026/08/17/20260817_050551_739_{347308B8-2FD0-4130-B3E3-D54B9FA43DC7}.xml	XML	264b6b83-f5df-4cea-bfd8-d8024c735cf0
1274	2026051500594	1	/2026/05/15/20260515_053017_630_{009B0B7C-25AC-495E-B731-3BA8307D1F6C}.dat	DAT	449795a0-ae16-4bed-948e-7d0a9678e393
1275	2026051500595	1	/2026/05/15/20260515_053021_930_{5F8A7DFE-35D0-4B6D-8E38-C284D677A3BF}.xml	XML	0f23888c-bd28-4c98-9140-27c2cf257318
1276	2026051500595	1	/2026/05/15/20260515_053021_930_{5F8A7DFE-35D0-4B6D-8E38-C284D677A3BF}.dat	DAT	0f23888c-bd28-4c98-9140-27c2cf257318
1277	2026051500596	1	/2026/05/15/20260515_053032_603_{22729DC4-4582-4458-9A22-4DC771CF7E25}.xml	XML	2c6ccb6e-96a6-4ad4-9c33-64e632672866
1278	2026051500596	1	/2026/05/15/20260515_053032_603_{22729DC4-4582-4458-9A22-4DC771CF7E25}.dat	DAT	2c6ccb6e-96a6-4ad4-9c33-64e632672866
1279	2026051500597	1	/2026/05/15/20260515_053036_206_{D8A4A9DC-9270-4104-B675-2A68FF48BDAE}.xml	XML	5075fda3-66a0-476c-831a-16b6e41f12c7
1280	2026051500597	1	/2026/05/15/20260515_053036_206_{D8A4A9DC-9270-4104-B675-2A68FF48BDAE}.dat	DAT	5075fda3-66a0-476c-831a-16b6e41f12c7
1281	2026051500598	1	/2026/05/15/20260515_053046_314_{A8D03741-3E0D-479B-8780-8C8EFD2B22FC}.xml	XML	2f33d107-6181-4778-b567-03da1f5a8c6c
1282	2026051500598	1	/2026/05/15/20260515_053046_314_{A8D03741-3E0D-479B-8780-8C8EFD2B22FC}.dat	DAT	2f33d107-6181-4778-b567-03da1f5a8c6c
1283	2026051500599	1	/2026/05/15/20260515_053049_922_{BC9C378E-EB89-4DA9-B4F5-34B9E3EE74C3}.xml	XML	418651c4-8eed-49e7-846a-9583e6cf4c4a
1284	2026051500599	1	/2026/05/15/20260515_053049_922_{BC9C378E-EB89-4DA9-B4F5-34B9E3EE74C3}.dat	DAT	418651c4-8eed-49e7-846a-9583e6cf4c4a
1285	2026051500600	1	/2026/05/15/20260515_053050_860_{DE6368A4-9B52-4D00-BA6E-702B7EF1C128}.xml	XML	79a17520-7335-4a8e-ae50-632c41f788c9
1286	2026051500600	1	/2026/05/15/20260515_053050_860_{DE6368A4-9B52-4D00-BA6E-702B7EF1C128}.dat	DAT	79a17520-7335-4a8e-ae50-632c41f788c9
1287	2026051500601	1	/2026/05/15/20260515_053054_922_{409C9306-AAC3-4EB5-9B0A-E49DCD5328FA}.xml	XML	fe895b13-29e9-4473-9315-2e95cb0f6326
1288	2026051500601	1	/2026/05/15/20260515_053054_922_{409C9306-AAC3-4EB5-9B0A-E49DCD5328FA}.dat	DAT	fe895b13-29e9-4473-9315-2e95cb0f6326
1289	2026051500602	1	/2026/05/15/20260515_053058_656_{5F252885-6C1B-43DF-80B5-CE3D2C13170E}.xml	XML	51882ab0-b1ac-498f-b9e0-c19588f058e1
1290	2026051500602	1	/2026/05/15/20260515_053058_656_{5F252885-6C1B-43DF-80B5-CE3D2C13170E}.dat	DAT	51882ab0-b1ac-498f-b9e0-c19588f058e1
1291	2026051500603	1	/2026/05/15/20260515_053102_622_{ECAE9432-E637-4C85-9753-CED6F2D54032}.xml	XML	22160058-a371-410a-9db1-3a73e714bba8
1292	2026051500603	1	/2026/05/15/20260515_053102_622_{ECAE9432-E637-4C85-9753-CED6F2D54032}.dat	DAT	22160058-a371-410a-9db1-3a73e714bba8
1293	2026060300001	1	/2026/06/03/20260603_030221_871_{33085E70-6F7F-45B7-A168-DEF5900E4025}.xml	XML	f4e8c016-7eeb-40a6-bad8-dff7c7ee703c
1294	2026060300001	1	/2026/06/03/20260603_030221_871_{33085E70-6F7F-45B7-A168-DEF5900E4025}.dat	DAT	f4e8c016-7eeb-40a6-bad8-dff7c7ee703c
1295	2026060300002	1	/2026/06/03/20260603_030226_035_{C62DF99A-07C7-4C81-AD37-DE30D46124B1}.xml	XML	e884c56e-b0d9-4b3c-b31c-f33dc98959d9
1296	2026060300002	1	/2026/06/03/20260603_030226_035_{C62DF99A-07C7-4C81-AD37-DE30D46124B1}.dat	DAT	e884c56e-b0d9-4b3c-b31c-f33dc98959d9
1297	2026060300003	1	/2026/06/03/20260603_030229_870_{473FF0CB-9BBF-4E2D-80C3-741697680775}.xml	XML	8933c4ae-16b9-4377-9381-0f49335aa6d0
1298	2026060300003	1	/2026/06/03/20260603_030229_870_{473FF0CB-9BBF-4E2D-80C3-741697680775}.dat	DAT	8933c4ae-16b9-4377-9381-0f49335aa6d0
1299	2026060300004	1	/2026/06/03/20260603_030239_391_{FF2FA488-8906-4DBA-ABD2-CDB15DB2D6BE}.xml	XML	3d091b3d-1ba4-4c91-bc28-d5eff3783817
1300	2026060300004	1	/2026/06/03/20260603_030239_391_{FF2FA488-8906-4DBA-ABD2-CDB15DB2D6BE}.dat	DAT	3d091b3d-1ba4-4c91-bc28-d5eff3783817
1301	2026060300005	1	/2026/06/03/20260603_030243_156_{3E25578C-7692-4C7B-B6E1-2845EC7F07B7}.xml	XML	199d603f-59ea-4c3e-9fe2-948ebf5c0e94
1302	2026060300005	1	/2026/06/03/20260603_030243_156_{3E25578C-7692-4C7B-B6E1-2845EC7F07B7}.dat	DAT	199d603f-59ea-4c3e-9fe2-948ebf5c0e94
1303	2026060300006	1	/2026/06/03/20260603_030252_907_{38721E04-3793-440E-88D2-D622EEEA235A}.xml	XML	dac8e8f9-9c47-4232-8530-f598e567f0a1
1304	2026060300006	1	/2026/06/03/20260603_030252_907_{38721E04-3793-440E-88D2-D622EEEA235A}.dat	DAT	dac8e8f9-9c47-4232-8530-f598e567f0a1
1305	2026060300007	1	/2026/06/03/20260603_030256_841_{73EA8D4E-1D59-40EC-867E-484DEF4F1765}.xml	XML	582e6068-f299-4fa6-976d-31ba4c9953f7
1306	2026060300007	1	/2026/06/03/20260603_030256_841_{73EA8D4E-1D59-40EC-867E-484DEF4F1765}.dat	DAT	582e6068-f299-4fa6-976d-31ba4c9953f7
1307	2026060800001	1	/2026/06/08/20260608_025027_565_{E45BC0E1-B915-4D4A-AF16-5DD50CD7F73B}.xml	XML	abafa40c-9022-4385-a706-7c5a8db8259a
1308	2026060800001	1	/2026/06/08/20260608_025027_565_{E45BC0E1-B915-4D4A-AF16-5DD50CD7F73B}.dat	DAT	abafa40c-9022-4385-a706-7c5a8db8259a
1309	2026060800002	1	/2026/06/08/20260608_025030_442_{0F7682D9-629F-483B-9BDB-872670E84709}.xml	XML	da7b6cf1-596e-4d7d-9f16-0214e560123c
1310	2026060800002	1	/2026/06/08/20260608_025030_442_{0F7682D9-629F-483B-9BDB-872670E84709}.dat	DAT	da7b6cf1-596e-4d7d-9f16-0214e560123c
1311	2026060800003	1	/2026/06/08/20260608_025040_668_{D9612585-4249-409C-8481-06E0684E28A6}.xml	XML	a333f6e3-1400-4c52-b424-01a15b95bb73
1312	2026060800003	1	/2026/06/08/20260608_025040_668_{D9612585-4249-409C-8481-06E0684E28A6}.dat	DAT	a333f6e3-1400-4c52-b424-01a15b95bb73
1313	2026061100001	1	/2026/06/11/20260611_114816_928_{42986029-70CB-41EF-ADDE-ACE6C47CE13A}.xml	XML	32bfed2b-7101-4fcb-83b2-4ff03e0937c6
1314	2026061100001	1	/2026/06/11/20260611_114816_928_{42986029-70CB-41EF-ADDE-ACE6C47CE13A}.dat	DAT	32bfed2b-7101-4fcb-83b2-4ff03e0937c6
1315	2026061100002	1	/2026/06/11/20260611_114821_238_{D9EAE0AA-27BA-4AE6-88E6-CAAB5B6F6FC9}.xml	XML	596af248-26cd-4d34-909a-e4705f1f05a8
1316	2026061100002	1	/2026/06/11/20260611_114821_238_{D9EAE0AA-27BA-4AE6-88E6-CAAB5B6F6FC9}.dat	DAT	596af248-26cd-4d34-909a-e4705f1f05a8
1317	2026061100003	1	/2026/06/11/20260611_114825_368_{4540E038-BD2A-4FD6-8A4A-30805EADA060}.xml	XML	d6a61a2f-ea3c-47f1-a844-d69005360d43
1318	2026061100003	1	/2026/06/11/20260611_114825_368_{4540E038-BD2A-4FD6-8A4A-30805EADA060}.dat	DAT	d6a61a2f-ea3c-47f1-a844-d69005360d43
1319	2026061100004	1	/2026/06/11/20260611_114835_283_{06A8A6F5-7716-44D8-83AE-11CE2DB4755D}.xml	XML	a3cdfe02-4e90-407a-bef6-26f2c9811b9b
1320	2026061100004	1	/2026/06/11/20260611_114835_283_{06A8A6F5-7716-44D8-83AE-11CE2DB4755D}.dat	DAT	a3cdfe02-4e90-407a-bef6-26f2c9811b9b
1321	2026061500001	1	/2026/06/15/20260615_024528_705_{E4C0D3F9-45A0-4619-97A6-9A802C93BB63}.xml	XML	1ed66b65-2452-4d40-97e1-1f626a0291bc
1322	2026061500001	1	/2026/06/15/20260615_024528_705_{E4C0D3F9-45A0-4619-97A6-9A802C93BB63}.dat	DAT	1ed66b65-2452-4d40-97e1-1f626a0291bc
1323	2026061500002	1	/2026/06/15/20260615_090804_656_{E54F5493-E3CF-41F4-824F-A01782ED7CD4}.xml	XML	26fcf0e6-fba2-477f-8ebe-34688a6cafd1
1324	2026061500002	1	/2026/06/15/20260615_090804_656_{E54F5493-E3CF-41F4-824F-A01782ED7CD4}.dat	DAT	26fcf0e6-fba2-477f-8ebe-34688a6cafd1
1325	2026061500003	1	/2026/06/15/20260615_090809_010_{B4FD4717-2FF3-4B7D-AA98-68CBD2E8232E}.xml	XML	6768f6c4-a631-487d-88ac-de0897ffda42
1326	2026061500003	1	/2026/06/15/20260615_090809_010_{B4FD4717-2FF3-4B7D-AA98-68CBD2E8232E}.dat	DAT	6768f6c4-a631-487d-88ac-de0897ffda42
1327	2026070800001	1	/2026/07/08/20260708_043217_305_{00634BE8-3E8B-46D1-A6AE-4205C02BB7E5}.xml	XML	23e96585-ff58-4229-a9aa-367608d7661d
1328	2026070800001	1	/2026/07/08/20260708_043217_305_{00634BE8-3E8B-46D1-A6AE-4205C02BB7E5}.dat	DAT	23e96585-ff58-4229-a9aa-367608d7661d
1329	2026070800002	1	/2026/07/08/20260708_043220_302_{BAECD5A5-4417-4CDC-96B1-594E33A12573}.xml	XML	97ad4669-52d2-432b-9710-82804ef1fb0c
1330	2026070800002	1	/2026/07/08/20260708_043220_302_{BAECD5A5-4417-4CDC-96B1-594E33A12573}.dat	DAT	97ad4669-52d2-432b-9710-82804ef1fb0c
1331	2026071400001	1	/2026/07/14/20260714_035438_211_{6FAA476A-41B5-4A03-B6F2-B20263AC7E1C}.xml	XML	bd26b23b-1021-4746-a02d-504e1b7ad63e
1332	2026071400001	1	/2026/07/14/20260714_035438_211_{6FAA476A-41B5-4A03-B6F2-B20263AC7E1C}.dat	DAT	bd26b23b-1021-4746-a02d-504e1b7ad63e
1333	2026071400002	1	/2026/07/14/20260714_035442_292_{71C3249D-3504-4E35-8215-EC653053354B}.xml	XML	022d211a-7a73-4db4-a5d6-e2f3d29aea94
1334	2026071400002	1	/2026/07/14/20260714_035442_292_{71C3249D-3504-4E35-8215-EC653053354B}.dat	DAT	022d211a-7a73-4db4-a5d6-e2f3d29aea94
1335	2026071500001	1	/2026/07/15/20260715_055634_417_{941DDD7E-97DB-4F11-9E3C-315BD48BAB32}.xml	XML	e85e2cfc-a96a-4a05-85a5-aadc433a0e2a
1336	2026071500001	1	/2026/07/15/20260715_055634_417_{941DDD7E-97DB-4F11-9E3C-315BD48BAB32}.dat	DAT	e85e2cfc-a96a-4a05-85a5-aadc433a0e2a
1337	2026071500002	1	/2026/07/15/20260715_055736_511_{D94C6A85-2B41-4482-B124-58C57EC90CD8}.xml	XML	c4d54bbe-7312-4423-89c0-73708cf06e25
1338	2026071500002	1	/2026/07/15/20260715_055736_511_{D94C6A85-2B41-4482-B124-58C57EC90CD8}.dat	DAT	c4d54bbe-7312-4423-89c0-73708cf06e25
1339	2026071500003	1	/2026/07/15/20260715_055740_529_{9E8592BD-3D92-415C-B1E9-C4A81827A111}.xml	XML	adf313f7-65a8-40ed-9b7d-91c12f2bd79c
1340	2026071500003	1	/2026/07/15/20260715_055740_529_{9E8592BD-3D92-415C-B1E9-C4A81827A111}.dat	DAT	adf313f7-65a8-40ed-9b7d-91c12f2bd79c
1341	2026071500004	1	/2026/07/15/20260715_055744_517_{E5722929-DDED-4549-B052-DA856A4A9834}.xml	XML	98687e85-81be-4021-ad3f-9d185a3e5e46
1342	2026071500004	1	/2026/07/15/20260715_055744_517_{E5722929-DDED-4549-B052-DA856A4A9834}.dat	DAT	98687e85-81be-4021-ad3f-9d185a3e5e46
1343	2026072000001	1	/2026/07/20/20260720_052125_551_{2654D64F-A5A0-45A8-A481-8086737CFF64}.xml	XML	ba6690c3-68eb-47b1-8282-c5bfe6170f84
1344	2026072000001	1	/2026/07/20/20260720_052125_551_{2654D64F-A5A0-45A8-A481-8086737CFF64}.dat	DAT	ba6690c3-68eb-47b1-8282-c5bfe6170f84
1345	2026072000002	1	/2026/07/20/20260720_052131_631_{67F3BBCC-60CF-4A4E-ADF1-79EA5093BD9F}.xml	XML	1a9f34ec-555b-4294-9406-1540ac4230cb
1346	2026072000002	1	/2026/07/20/20260720_052131_631_{67F3BBCC-60CF-4A4E-ADF1-79EA5093BD9F}.dat	DAT	1a9f34ec-555b-4294-9406-1540ac4230cb
1347	2026072000003	1	/2026/07/20/20260720_052137_648_{BD9292BD-BC66-4309-A17D-0D8B3909AF41}.xml	XML	180a1a92-5582-41d8-8f56-32d8e7256f25
1348	2026072000003	1	/2026/07/20/20260720_052137_648_{BD9292BD-BC66-4309-A17D-0D8B3909AF41}.dat	DAT	180a1a92-5582-41d8-8f56-32d8e7256f25
1349	2026072000004	1	/2026/07/20/20260720_052144_177_{2B07D5DE-AB94-427E-BD86-78D6F7795374}.xml	XML	5d0b58c9-c661-4a99-8aba-9882fada94b8
1350	2026072000004	1	/2026/07/20/20260720_052144_177_{2B07D5DE-AB94-427E-BD86-78D6F7795374}.dat	DAT	5d0b58c9-c661-4a99-8aba-9882fada94b8
1659	2026072600001	1	/2026/07/26/20260726_040146_640_{8FE0D3D6-EA05-47CB-91A6-50F7537CEF24}.xml	XML	3a6ccf95-8710-4a36-814b-1bd9bf08c19d
1660	2026072600001	1	/2026/07/26/20260726_040146_640_{8FE0D3D6-EA05-47CB-91A6-50F7537CEF24}.dat	DAT	3a6ccf95-8710-4a36-814b-1bd9bf08c19d
1661	2026072600002	1	/2026/07/26/20260726_040150_803_{7A081EA1-BA48-4E2A-96EF-0156B6670BF3}.xml	XML	c18d7aaf-ccdc-4f39-8e6a-e4598f6cdcbc
1662	2026072600002	1	/2026/07/26/20260726_040150_803_{7A081EA1-BA48-4E2A-96EF-0156B6670BF3}.dat	DAT	c18d7aaf-ccdc-4f39-8e6a-e4598f6cdcbc
1663	2026072600003	1	/2026/07/26/20260726_040155_015_{99A6BAFB-6927-4BCB-BD21-8C6B34DA0201}.xml	XML	dd7133db-bdc8-47de-9acc-9c4cb52121f0
1664	2026072600003	1	/2026/07/26/20260726_040155_015_{99A6BAFB-6927-4BCB-BD21-8C6B34DA0201}.dat	DAT	dd7133db-bdc8-47de-9acc-9c4cb52121f0
1665	2026072600004	1	/2026/07/26/20260726_040205_737_{94B9A497-7FF8-4794-8DB9-48314713B429}.xml	XML	69f04f00-9380-4ce5-9dec-52a14c96a61d
1666	2026072600004	1	/2026/07/26/20260726_040205_737_{94B9A497-7FF8-4794-8DB9-48314713B429}.dat	DAT	69f04f00-9380-4ce5-9dec-52a14c96a61d
1667	2026072600005	1	/2026/07/26/20260726_040209_469_{88952FBD-C52D-4808-8C47-6B13E35AB4AD}.xml	XML	8f69bd67-3d83-4f0b-bf44-374c5faba30f
1668	2026072600005	1	/2026/07/26/20260726_040209_469_{88952FBD-C52D-4808-8C47-6B13E35AB4AD}.dat	DAT	8f69bd67-3d83-4f0b-bf44-374c5faba30f
1669	2026072600006	1	/2026/07/26/20260726_040219_069_{4B979F0B-D5C8-47A3-875F-C834836EFC5C}.xml	XML	cc216dfb-85a3-421f-afa0-9fe1fc141949
1670	2026072600006	1	/2026/07/26/20260726_040219_069_{4B979F0B-D5C8-47A3-875F-C834836EFC5C}.dat	DAT	cc216dfb-85a3-421f-afa0-9fe1fc141949
1671	2026072600007	1	/2026/07/26/20260726_040223_039_{6F79AAE2-0EED-4CFB-9EA5-B09FFC72F4E6}.xml	XML	90982c01-5350-401d-abae-11b685afb628
1672	2026072600007	1	/2026/07/26/20260726_040223_039_{6F79AAE2-0EED-4CFB-9EA5-B09FFC72F4E6}.dat	DAT	90982c01-5350-401d-abae-11b685afb628
1673	2026072600008	1	/2026/07/26/20260726_040232_544_{12EB48CC-67B8-44A7-BADC-C3C43DA4F50B}.xml	XML	80e70aa1-83e7-4b59-9015-6aad94e2c5c9
1674	2026072600008	1	/2026/07/26/20260726_040232_544_{12EB48CC-67B8-44A7-BADC-C3C43DA4F50B}.dat	DAT	80e70aa1-83e7-4b59-9015-6aad94e2c5c9
1675	2026072600009	1	/2026/07/26/20260726_040236_697_{82A9AC98-351E-4987-BFC7-EF58D56EB826}.xml	XML	1a297ff8-e558-4cbf-8b65-cef7ea92f5bd
\.


--
-- Data for Name: exam_measure_history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_measure_history (serial_no, exam_id, modify_measure_date_time, user_id) FROM stdin;
41	2026051500597	2026-05-15 17:41:04	ECG
42	2026051500595	2026-05-15 17:41:23	ECG
43	2026051500593	2026-05-15 17:42:24	ECG
44	2026051500591	2026-05-15 17:43:00	ECG
45	2026051500588	2026-05-15 17:43:18	ECG
46	2026051500586	2026-05-15 17:43:39	ECG
47	2026051500582	2026-05-15 17:44:22	ECG
48	2026051500577	2026-05-15 17:44:56	ECG
49	2026051500572	2026-05-15 17:45:26	ECG
50	2026051500569	2026-05-15 17:45:51	ECG
51	2026051500567	2026-05-15 17:46:08	ECG
52	2026051500563	2026-05-15 17:46:25	ECG
53	2026051500561	2026-05-15 17:46:44	ECG
54	2026051500558	2026-05-15 17:47:06	ECG
55	2026051500556	2026-05-15 17:47:25	ECG
56	2026051500552	2026-05-15 17:47:46	ECG
57	2026051500548	2026-05-15 17:48:11	ECG
58	2026051500546	2026-05-15 17:48:29	ECG
59	2026051500541	2026-05-15 17:48:44	ECG
60	2026051500538	2026-05-15 17:49:02	ECG
61	2026051500536	2026-05-15 17:49:25	ECG
62	2026051500531	2026-05-15 17:49:42	ECG
63	2026051500529	2026-05-15 17:50:01	ECG
64	2026051500527	2026-05-15 17:54:11	ECG
65	2026051500525	2026-05-15 17:54:30	ECG
66	2026051500523	2026-05-15 17:54:48	ECG
67	2026051500521	2026-05-15 17:55:34	ECG
68	2026051500519	2026-05-15 17:55:51	ECG
69	2026051500516	2026-05-15 17:56:09	ECG
70	2026051500513	2026-05-15 17:56:28	ECG
71	2026051500511	2026-05-15 17:56:45	ECG
72	2026051500508	2026-05-15 17:57:06	ECG
73	2026051500506	2026-05-15 17:57:23	ECG
74	2026051500504	2026-05-15 17:57:43	ECG
75	2026051500502	2026-05-15 17:58:04	ECG
77	2026072800003	2026-07-28 15:56:51	ECG
78	2026072800003	2026-07-28 16:08:16	ECG
79	2026060800001	2026-08-11 15:53:15	ECG
\.


--
-- Data for Name: exam_patient_history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_patient_history (serial_no, exam_id, modify_patient_date_time, user_id) FROM stdin;
35	2026051500496	2026-05-15 17:19:59	ECG
36	2026051500498	2026-05-15 17:20:21	ECG
37	2026051500500	2026-05-15 17:20:35	ECG
38	2026051500502	2026-05-15 17:20:50	ECG
39	2026051500504	2026-05-15 17:21:04	ECG
40	2026051500506	2026-05-15 17:21:18	ECG
41	2026051500508	2026-05-15 17:21:32	ECG
42	2026051500511	2026-05-15 17:21:50	ECG
43	2026051500513	2026-05-15 17:22:04	ECG
44	2026051500516	2026-05-15 17:22:22	ECG
45	2026051500521	2026-05-15 17:22:55	ECG
46	2026051500523	2026-05-15 17:23:09	ECG
47	2026051500525	2026-05-15 17:23:23	ECG
48	2026051500527	2026-05-15 17:23:37	ECG
49	2026051500529	2026-05-15 17:23:51	ECG
50	2026051500531	2026-05-15 17:24:05	ECG
51	2026051500536	2026-05-15 17:24:32	ECG
52	2026051500538	2026-05-15 17:24:45	ECG
53	2026051500541	2026-05-15 17:25:03	ECG
54	2026051500546	2026-05-15 17:25:30	ECG
55	2026051500548	2026-05-15 17:25:43	ECG
56	2026051500552	2026-05-15 17:26:04	ECG
57	2026051500554	2026-05-15 17:26:12	ECG
58	2026051500556	2026-05-15 17:26:26	ECG
59	2026051500561	2026-05-15 17:26:57	ECG
60	2026051500563	2026-05-15 17:27:11	ECG
61	2026051500567	2026-05-15 17:27:34	ECG
62	2026051500569	2026-05-15 17:27:49	ECG
63	2026051500571	2026-05-15 17:27:54	ECG
64	2026051500572	2026-05-15 17:28:04	ECG
65	2026051500575	2026-05-15 17:28:23	ECG
66	2026051500577	2026-05-15 17:28:37	ECG
67	2026051500579	2026-05-15 17:28:44	ECG
68	2026051500580	2026-05-15 17:28:55	ECG
69	2026051500582	2026-05-15 17:29:09	ECG
70	2026051500586	2026-05-15 17:29:31	ECG
71	2026051500588	2026-05-15 17:29:46	ECG
72	2026051500591	2026-05-15 17:30:03	ECG
73	2026051500593	2026-05-15 17:30:17	ECG
74	2026051500595	2026-05-15 17:30:32	ECG
75	2026051500597	2026-05-15 17:30:46	ECG
76	2026060300001	2026-06-03 15:02:25	ECG
77	2026061500002	2026-06-15 21:08:08	ECG
78	2026070800002	2026-07-08 16:32:29	ECG
79	2026070800002	2026-07-08 16:33:05	ECG
\.


--
-- Data for Name: exam_print_history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_print_history (serial_no, exam_id, print_date_time, user_id) FROM stdin;
11	2026060800003	2026-06-08 14:52:13	ECG
12	2026060800003	2026-06-08 14:52:22	ECG
13	2026060800003	2026-06-08 14:52:32	ECG
14	2026060800003	2026-06-08 14:53:06	ECG
15	2026060800003	2026-06-08 14:53:25	ECG
16	2026060800003	2026-06-08 14:54:37	ECG
17	2026060800002	2026-06-08 14:55:28	ECG
\.


--
-- Data for Name: exam_priority_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_priority_dict (serial_no, priority_code, priority_name) FROM stdin;
1	R	Routine
2	E	Emergent
\.


--
-- Data for Name: exam_reading_history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_reading_history (serial_no, exam_id, reading_date_time, user_id) FROM stdin;
99	2026051500597	2026-05-15 17:40:52	ECG
100	2026051500595	2026-05-15 17:41:11	ECG
101	2026051500593	2026-05-15 17:42:06	ECG
102	2026051500593	2026-05-15 17:42:13	ECG
103	2026051500591	2026-05-15 17:42:48	ECG
104	2026051500588	2026-05-15 17:43:06	ECG
105	2026051500586	2026-05-15 17:43:26	ECG
106	2026051500582	2026-05-15 17:44:11	ECG
107	2026051500580	2026-05-15 17:44:32	ECG
108	2026051500577	2026-05-15 17:44:44	ECG
109	2026051500575	2026-05-15 17:45:00	ECG
110	2026051500572	2026-05-15 17:45:14	ECG
111	2026051500569	2026-05-15 17:45:38	ECG
112	2026051500567	2026-05-15 17:45:56	ECG
113	2026051500563	2026-05-15 17:46:13	ECG
114	2026051500561	2026-05-15 17:46:29	ECG
115	2026051500558	2026-05-15 17:46:55	ECG
116	2026051500556	2026-05-15 17:47:14	ECG
117	2026051500552	2026-05-15 17:47:34	ECG
118	2026051500548	2026-05-15 17:47:59	ECG
119	2026051500546	2026-05-15 17:48:17	ECG
120	2026051500541	2026-05-15 17:48:33	ECG
121	2026051500538	2026-05-15 17:48:50	ECG
122	2026051500536	2026-05-15 17:49:13	ECG
123	2026051500531	2026-05-15 17:49:30	ECG
124	2026051500529	2026-05-15 17:49:49	ECG
125	2026051500527	2026-05-15 17:53:59	ECG
126	2026051500525	2026-05-15 17:54:18	ECG
127	2026051500523	2026-05-15 17:54:36	ECG
128	2026051500521	2026-05-15 17:55:21	ECG
129	2026051500519	2026-05-15 17:55:39	ECG
130	2026051500516	2026-05-15 17:55:57	ECG
131	2026051500513	2026-05-15 17:56:16	ECG
132	2026051500511	2026-05-15 17:56:33	ECG
133	2026051500508	2026-05-15 17:56:54	ECG
134	2026051500506	2026-05-15 17:57:11	ECG
135	2026051500504	2026-05-15 17:57:31	ECG
136	2026051500502	2026-05-15 17:57:51	ECG
137	2026051500602	2026-05-27 11:30:49	ECG
138	2026051500594	2026-05-28 16:31:00	ECG
139	2026051500595	2026-05-28 16:34:53	ECG
140	2026051500594	2026-05-28 16:36:14	ECG
141	2026051500595	2026-05-28 16:36:42	ECG
142	2026051500594	2026-05-28 16:39:35	ECG
143	2026060300007	2026-06-03 15:05:08	ECG
144	2026060300006	2026-06-03 15:06:53	ECG
145	2026060300005	2026-06-03 15:08:50	ECG
146	2026060300004	2026-06-03 15:09:38	ECG
147	2026060300003	2026-06-03 15:10:20	ECG
148	2026060300002	2026-06-03 15:13:01	ECG
149	2026060800003	2026-06-08 14:51:19	ECG
150	2026060800002	2026-06-08 14:55:05	ECG
151	2026060800002	2026-06-08 15:44:52	ECG
152	2026061100001	2026-06-11 11:48:58	ECG
153	2026061100001	2026-06-11 11:51:52	ECG
154	2026061100002	2026-06-11 11:54:20	ECG
155	2026061100003	2026-06-11 11:55:31	ECG
156	2026061100004	2026-06-11 11:57:46	ECG
157	2026061100004	2026-06-12 19:48:53	ECG
158	2026061500001	2026-06-15 14:45:43	ECG
159	2026061500002	2026-06-15 21:08:36	ECG
160	2026061100001	2026-06-25 14:29:29	ECG
161	2026061100002	2026-06-25 14:30:01	ECG
162	2026061100003	2026-06-25 14:30:31	ECG
163	2026061100004	2026-06-25 14:30:37	ECG
164	2026061100004	2026-06-25 16:08:29	ECG
165	2026061500003	2026-07-02 13:54:08	ECG
166	2026061500003	2026-07-02 14:10:35	ECG
167	2026071400001	2026-07-14 15:55:00	ECG
168	2026071400002	2026-07-14 15:55:09	ECG
169	2026071400002	2026-07-14 15:59:13	ECG
170	2026071400002	2026-07-15 17:57:56	ECG
171	2026071500004	2026-07-15 17:58:07	ECG
172	2026071500003	2026-07-15 17:58:32	ECG
173	2026071500001	2026-07-15 17:58:45	ECG
174	2026071500002	2026-07-15 17:59:18	ECG
175	2026071500001	2026-07-15 18:01:07	ECG
179	2026072300154	2026-07-23 20:05:33	ECG
180	2026072000004	2026-07-26 15:49:16	ECG
181	2026072600001	2026-07-26 16:03:32	ECG
182	2026072600002	2026-07-26 16:07:15	ECG
183	2026072600003	2026-07-26 16:07:47	ECG
184	2026072600004	2026-07-26 16:07:54	ECG
185	2026072600006	2026-07-26 16:08:20	ECG
186	2026072600007	2026-07-26 16:08:34	ECG
187	2026072600008	2026-07-26 16:08:39	ECG
188	2026072600010	2026-07-26 16:08:53	ECG
189	2026072600011	2026-07-26 16:09:06	ECG
190	2026072600012	2026-07-26 16:09:40	ECG
191	2026072600013	2026-07-26 16:09:45	ECG
192	2026072600014	2026-07-26 16:09:58	ECG
194	2026072800003	2026-07-28 15:56:33	ECG
195	2026072800003	2026-07-28 16:08:24	ECG
196	2026072800004	2026-07-28 16:08:31	ECG
197	2026072600014	2026-08-05 18:13:39	ECG
198	2026072600012	2026-08-05 18:15:33	ECG
199	2026072600009	2026-08-05 18:16:28	ECG
200	2026072600005	2026-08-05 18:17:24	ECG
201	2026072600003	2026-08-05 18:18:07	ECG
202	2026072600012	2026-08-11 10:16:30	ECG
203	2026072600012	2026-08-11 10:17:02	ECG
204	2026060800001	2026-08-11 15:46:45	ECG
205	2026060800002	2026-08-11 15:48:52	ECG
206	2026060800003	2026-08-11 15:49:27	ECG
207	2026060800001	2026-08-11 15:52:51	ECG
208	2026081200001	2026-08-12 10:32:50	ECG
209	2026081200002	2026-08-12 10:33:27	ECG
210	2026081700001	2026-08-17 17:06:02	ECG
\.


--
-- Data for Name: exam_reason_history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_reason_history (serial_no, exam_id, modify_reason_date_time, user_id, reason_statements) FROM stdin;
2	2026072800003	2026-07-28 15:56:51	ECG	\N
3	2026072800003	2026-07-28 16:08:16	ECG	\N
4	2026060800001	2026-08-11 15:53:15	ECG	\N
\.


--
-- Data for Name: exam_record_collection; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_record_collection (appoint_id, exam_id, performed_by, exam_class, exam_item, patient_id, unit, mailing_address, zip_code, phone_number, age, age_unit, body_height, body_height_unit, body_weight, body_weight_unit, systolic_pressure, diastolic_pressure, pressure_unit, exam_reason, doctor_advice, clin_symp, phys_sign, relevant_lab_test, relevant_diag, patient_source, visit_id, ward_no, sickbed_no, req_date_time, req_dept_name, req_physician, req_memo, device_id, exam_date_time, technician, report_date_time, reporter, clin_diag, result_status, custom_1, custom_2, medicine_history, patient_statement, disease_history, regist_user_id, regist_date_time, order_date_time, severity, pacemake, print_status, reason_statements, diag_result, queue_serial_number, call_status, consultation_status, upload_status, export_status, change_status, diagsync_status, filedelivery_status, heart_rate, p_duration, pr_interval, qrs_duration, qt_interval, qtc_interval, p_axis, qrs_axis, t_axis, file_guid, record_guid, priority, fee, currency_unit, consultation_purpose, req_consultation_physician, req_consultation_date_time, public_key, collecttype, digital_signature, req_dept, collect_time, patient_name, date_of_birth, race, sex) FROM stdin;
\.


--
-- Data for Name: exam_result_status_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_result_status_dict (exam_result_status_code, exam_result_status_name) FROM stdin;
0	Request
1	Completed Order
2	Completed
3	Confirmed
4	Disabled
5	Diagnosing
6	Diagnosed
7	Reviewed
8	uploading
\.


--
-- Data for Name: exam_savereport_history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_savereport_history (serial_no, exam_id, savereport_date_time, user_id, format) FROM stdin;
15	2026060300007	2026-06-03 15:05:20	ECG	PDF
16	2026060300006	2026-06-03 15:07:12	ECG	PDF
17	2026060300005	2026-06-03 15:08:56	ECG	PDF
18	2026060300004	2026-06-03 15:09:46	ECG	PDF
19	2026060300003	2026-06-03 15:10:24	ECG	PDF
20	2026060300002	2026-06-03 15:13:08	ECG	PDF
21	2026060800002	2026-06-08 14:55:53	ECG	PDF
22	2026060800002	2026-06-08 15:36:27	ECG	PDF
23	2026061100001	2026-06-25 14:29:39	ECG	PDF
24	2026061100002	2026-06-25 14:30:06	ECG	PDF
25	2026061100004	2026-06-25 14:30:42	ECG	PDF
26	2026061100004	2026-06-26 11:31:00	ECG	PDF
27	2026061100004	2026-06-26 11:32:10	ECG	PDF
28	2026061100004	2026-06-26 11:33:11	ECG	PDF
29	2026061100004	2026-06-26 11:34:01	ECG	PDF
30	2026061100004	2026-06-26 11:34:26	ECG	PDF
31	2026061100004	2026-06-26 11:34:43	ECG	PDF
32	2026071500004	2026-07-15 17:58:23	ECG	PDF
33	2026071500003	2026-07-15 17:58:37	ECG	PDF
34	2026071500002	2026-07-15 17:59:23	ECG	PDF
35	2026071500001	2026-07-15 18:01:11	ECG	PDF
38	2026072600001	2026-07-26 16:04:23	ECG	PDF
39	2026072600002	2026-07-26 16:07:25	ECG	PDF
40	2026072600004	2026-07-26 16:07:59	ECG	PDF
41	2026072600006	2026-07-26 16:08:25	ECG	PDF
42	2026072600008	2026-07-26 16:08:44	ECG	PDF
43	2026072600010	2026-07-26 16:08:57	ECG	PDF
44	2026072600011	2026-07-26 16:09:11	ECG	PDF
45	2026072600013	2026-07-26 16:09:49	ECG	PDF
46	2026072600014	2026-08-05 18:13:52	ECG	PDF
47	2026072600012	2026-08-05 18:15:46	ECG	PDF
48	2026072600009	2026-08-05 18:16:33	ECG	PDF
49	2026072600005	2026-08-05 18:17:31	ECG	PDF
50	2026072600003	2026-08-05 18:18:13	ECG	PDF
51	2026060800001	2026-08-11 15:54:28	ECG	PDF
\.


--
-- Data for Name: exam_upload_history; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exam_upload_history (serial_no, exam_id, upload_date_time, user_id) FROM stdin;
\.


--
-- Data for Name: exercise_ecg_code; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.exercise_ecg_code (code, id, is_valid, serial_number) FROM stdin;
\.


--
-- Data for Name: export_status_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.export_status_dict (serial_no, export_code, export_name) FROM stdin;
1	UNEXPORTED	Nonexport
2	EXPORTED	Export
\.


--
-- Data for Name: filedelivery_status_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.filedelivery_status_dict (serial_no, filedelivery_code, filedelivery_name) FROM stdin;
1	UNDELIVERIED	UNDELIVERIED
2	DELIVERIED	DELIVERIED
\.


--
-- Data for Name: in_diagnosing; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.in_diagnosing (exam_id, user_id, user_ip, bak_status) FROM stdin;
\.


--
-- Data for Name: item_status_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.item_status_dict (status_code, status_name) FROM stdin;
0	Reserved
1	Normal
\.


--
-- Data for Name: key_info; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.key_info (register_code, register_date, expired_date, registered_number, identity_code, is_valid) FROM stdin;
\.


--
-- Data for Name: match_style_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.match_style_dict (serial_no, match_style_code, match_style_name) FROM stdin;
1	AUTO	AUTO
2	MANUAL	MANUAL
\.


--
-- Data for Name: media_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.media_dict (id, media_name, media_type, host_name, port, user_name, user_pwd, current_media) FROM stdin;
1	Server	FTP	192.168.1.245	21	ENSData	ENSData	1
\.


--
-- Data for Name: message_group; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.message_group (group_id, group_name, create_by) FROM stdin;
\.


--
-- Data for Name: message_group_of_user; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.message_group_of_user (user_id, group_id) FROM stdin;
\.


--
-- Data for Name: message_records; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.message_records (serial_no, src_user_id, dest_user_id, group_id, message_number, message_type, message_content, create_date, is_valid) FROM stdin;
75	ECG	李志政	\N	admin20260515174408922	3	2026051500586|R	2026-05-15 17:44:08.923191	1
76	ECG	刘江龙	\N	admin20260515174408922	3	2026051500586|R	2026-05-15 17:44:08.924191	1
77	ECG	彭莎	\N	admin20260515174408922	3	2026051500586|R	2026-05-15 17:44:08.924191	1
78	ECG	李执政	\N	admin20260515174408922	3	2026051500586|R	2026-05-15 17:44:08.92519	1
80	ECG	李志政	\N	admin20260515174431051	3	2026051500582|R	2026-05-15 17:44:31.052723	1
81	ECG	刘江龙	\N	admin20260515174431051	3	2026051500582|R	2026-05-15 17:44:31.053722	1
82	ECG	彭莎	\N	admin20260515174431051	3	2026051500582|R	2026-05-15 17:44:31.054722	1
83	ECG	李执政	\N	admin20260515174431051	3	2026051500582|R	2026-05-15 17:44:31.055722	1
85	ECG	李志政	\N	admin20260515174459458	3	2026051500577|R	2026-05-15 17:44:59.460012	1
86	ECG	刘江龙	\N	admin20260515174459458	3	2026051500577|R	2026-05-15 17:44:59.461011	1
87	ECG	彭莎	\N	admin20260515174459458	3	2026051500577|R	2026-05-15 17:44:59.462011	1
88	ECG	李执政	\N	admin20260515174459458	3	2026051500577|R	2026-05-15 17:44:59.463011	1
90	ECG	李志政	\N	admin20260515174533528	3	2026051500572|R	2026-05-15 17:45:33.529524	1
91	ECG	刘江龙	\N	admin20260515174533528	3	2026051500572|R	2026-05-15 17:45:33.530524	1
92	ECG	彭莎	\N	admin20260515174533528	3	2026051500572|R	2026-05-15 17:45:33.532523	1
93	ECG	李执政	\N	admin20260515174533528	3	2026051500572|R	2026-05-15 17:45:33.533523	1
95	ECG	李志政	\N	admin20260515174553645	3	2026051500569|R	2026-05-15 17:45:53.645784	1
96	ECG	刘江龙	\N	admin20260515174553645	3	2026051500569|R	2026-05-15 17:45:53.646784	1
97	ECG	彭莎	\N	admin20260515174553645	3	2026051500569|R	2026-05-15 17:45:53.647783	1
98	ECG	李执政	\N	admin20260515174553645	3	2026051500569|R	2026-05-15 17:45:53.648783	1
100	ECG	李志政	\N	admin20260515174611516	3	2026051500567|R	2026-05-15 17:46:11.517486	1
101	ECG	刘江龙	\N	admin20260515174611516	3	2026051500567|R	2026-05-15 17:46:11.518486	1
102	ECG	彭莎	\N	admin20260515174611516	3	2026051500567|R	2026-05-15 17:46:11.519486	1
103	ECG	李执政	\N	admin20260515174611516	3	2026051500567|R	2026-05-15 17:46:11.520485	1
105	ECG	李志政	\N	admin20260515174627963	3	2026051500563|R	2026-05-15 17:46:27.965974	1
106	ECG	刘江龙	\N	admin20260515174627963	3	2026051500563|R	2026-05-15 17:46:27.966974	1
107	ECG	彭莎	\N	admin20260515174627963	3	2026051500563|R	2026-05-15 17:46:27.967973	1
108	ECG	李执政	\N	admin20260515174627963	3	2026051500563|R	2026-05-15 17:46:27.968973	1
110	ECG	李志政	\N	admin20260515174653181	3	2026051500561|R	2026-05-15 17:46:53.182945	1
111	ECG	刘江龙	\N	admin20260515174653181	3	2026051500561|R	2026-05-15 17:46:53.183944	1
112	ECG	彭莎	\N	admin20260515174653181	3	2026051500561|R	2026-05-15 17:46:53.184944	1
113	ECG	李执政	\N	admin20260515174653181	3	2026051500561|R	2026-05-15 17:46:53.185944	1
115	ECG	李志政	\N	admin20260515174709128	3	2026051500558|R	2026-05-15 17:47:09.130873	1
116	ECG	刘江龙	\N	admin20260515174709128	3	2026051500558|R	2026-05-15 17:47:09.131873	1
117	ECG	彭莎	\N	admin20260515174709128	3	2026051500558|R	2026-05-15 17:47:09.132873	1
118	ECG	李执政	\N	admin20260515174709128	3	2026051500558|R	2026-05-15 17:47:09.133873	1
120	ECG	李志政	\N	admin20260515174727437	3	2026051500556|R	2026-05-15 17:47:27.438988	1
121	ECG	刘江龙	\N	admin20260515174727437	3	2026051500556|R	2026-05-15 17:47:27.439988	1
122	ECG	彭莎	\N	admin20260515174727437	3	2026051500556|R	2026-05-15 17:47:27.440987	1
50	ECG	李志政	\N	admin20260515174109765	3	2026051500597|R	2026-05-15 17:41:09.767289	1
51	ECG	刘江龙	\N	admin20260515174109765	3	2026051500597|R	2026-05-15 17:41:09.768289	1
52	ECG	彭莎	\N	admin20260515174109765	3	2026051500597|R	2026-05-15 17:41:09.770289	1
53	ECG	李执政	\N	admin20260515174109765	3	2026051500597|R	2026-05-15 17:41:09.771288	1
123	ECG	李执政	\N	admin20260515174727437	3	2026051500556|R	2026-05-15 17:47:27.441987	1
55	ECG	李志政	\N	admin20260515174205034	3	2026051500595|R	2026-05-15 17:42:05.035773	1
56	ECG	刘江龙	\N	admin20260515174205034	3	2026051500595|R	2026-05-15 17:42:05.035773	1
57	ECG	彭莎	\N	admin20260515174205034	3	2026051500595|R	2026-05-15 17:42:05.036773	1
58	ECG	李执政	\N	admin20260515174205034	3	2026051500595|R	2026-05-15 17:42:05.037772	1
60	ECG	李志政	\N	admin20260515174245101	3	2026051500593|R	2026-05-15 17:42:45.102936	1
61	ECG	刘江龙	\N	admin20260515174245101	3	2026051500593|R	2026-05-15 17:42:45.107934	1
62	ECG	彭莎	\N	admin20260515174245101	3	2026051500593|R	2026-05-15 17:42:45.111933	1
63	ECG	李执政	\N	admin20260515174245101	3	2026051500593|R	2026-05-15 17:42:45.115931	1
125	ECG	李志政	\N	admin20260515174757288	3	2026051500552|R	2026-05-15 17:47:57.289326	1
65	ECG	李志政	\N	admin20260515174303954	3	2026051500591|R	2026-05-15 17:43:03.955896	1
66	ECG	刘江龙	\N	admin20260515174303954	3	2026051500591|R	2026-05-15 17:43:03.956895	1
67	ECG	彭莎	\N	admin20260515174303954	3	2026051500591|R	2026-05-15 17:43:03.957895	1
68	ECG	李执政	\N	admin20260515174303954	3	2026051500591|R	2026-05-15 17:43:03.958895	1
126	ECG	刘江龙	\N	admin20260515174757288	3	2026051500552|R	2026-05-15 17:47:57.290326	1
70	ECG	李志政	\N	admin20260515174320173	3	2026051500588|R	2026-05-15 17:43:20.174856	1
71	ECG	刘江龙	\N	admin20260515174320173	3	2026051500588|R	2026-05-15 17:43:20.175855	1
72	ECG	彭莎	\N	admin20260515174320173	3	2026051500588|R	2026-05-15 17:43:20.176855	1
73	ECG	李执政	\N	admin20260515174320173	3	2026051500588|R	2026-05-15 17:43:20.176855	1
127	ECG	彭莎	\N	admin20260515174757288	3	2026051500552|R	2026-05-15 17:47:57.292325	1
128	ECG	李执政	\N	admin20260515174757288	3	2026051500552|R	2026-05-15 17:47:57.293325	1
130	ECG	李志政	\N	admin20260515174815889	3	2026051500548|R	2026-05-15 17:48:15.891253	1
131	ECG	刘江龙	\N	admin20260515174815889	3	2026051500548|R	2026-05-15 17:48:15.892252	1
132	ECG	彭莎	\N	admin20260515174815889	3	2026051500548|R	2026-05-15 17:48:15.896251	1
133	ECG	李执政	\N	admin20260515174815889	3	2026051500548|R	2026-05-15 17:48:15.897251	1
135	ECG	李志政	\N	admin20260515174831094	3	2026051500546|R	2026-05-15 17:48:31.096268	1
136	ECG	刘江龙	\N	admin20260515174831094	3	2026051500546|R	2026-05-15 17:48:31.097268	1
137	ECG	彭莎	\N	admin20260515174831094	3	2026051500546|R	2026-05-15 17:48:31.098267	1
138	ECG	李执政	\N	admin20260515174831094	3	2026051500546|R	2026-05-15 17:48:31.099267	1
140	ECG	李志政	\N	admin20260515174846006	3	2026051500541|R	2026-05-15 17:48:46.00799	1
141	ECG	刘江龙	\N	admin20260515174846006	3	2026051500541|R	2026-05-15 17:48:46.00899	1
142	ECG	彭莎	\N	admin20260515174846006	3	2026051500541|R	2026-05-15 17:48:46.009989	1
143	ECG	李执政	\N	admin20260515174846006	3	2026051500541|R	2026-05-15 17:48:46.010989	1
145	ECG	李志政	\N	admin20260515174908834	3	2026051500538|R	2026-05-15 17:49:08.83675	1
146	ECG	刘江龙	\N	admin20260515174908834	3	2026051500538|R	2026-05-15 17:49:08.83775	1
147	ECG	彭莎	\N	admin20260515174908834	3	2026051500538|R	2026-05-15 17:49:08.838749	1
148	ECG	李执政	\N	admin20260515174908834	3	2026051500538|R	2026-05-15 17:49:08.839749	1
150	ECG	李志政	\N	admin20260515174927433	3	2026051500536|R	2026-05-15 17:49:27.434773	1
151	ECG	刘江龙	\N	admin20260515174927433	3	2026051500536|R	2026-05-15 17:49:27.435773	1
152	ECG	彭莎	\N	admin20260515174927433	3	2026051500536|R	2026-05-15 17:49:27.437772	1
153	ECG	李执政	\N	admin20260515174927433	3	2026051500536|R	2026-05-15 17:49:27.438772	1
155	ECG	李志政	\N	admin20260515174944772	3	2026051500531|R	2026-05-15 17:49:44.772754	1
156	ECG	刘江龙	\N	admin20260515174944772	3	2026051500531|R	2026-05-15 17:49:44.773754	1
157	ECG	彭莎	\N	admin20260515174944772	3	2026051500531|R	2026-05-15 17:49:44.774754	1
158	ECG	李执政	\N	admin20260515174944772	3	2026051500531|R	2026-05-15 17:49:44.774754	1
160	ECG	李志政	\N	admin20260515175008207	3	2026051500529|R	2026-05-15 17:50:08.208247	1
161	ECG	刘江龙	\N	admin20260515175008207	3	2026051500529|R	2026-05-15 17:50:08.209247	1
162	ECG	彭莎	\N	admin20260515175008207	3	2026051500529|R	2026-05-15 17:50:08.210247	1
163	ECG	李执政	\N	admin20260515175008207	3	2026051500529|R	2026-05-15 17:50:08.211246	1
165	ECG	李志政	\N	admin20260515175416444	3	2026051500527|R	2026-05-15 17:54:16.444588	1
166	ECG	刘江龙	\N	admin20260515175416444	3	2026051500527|R	2026-05-15 17:54:16.445588	1
167	ECG	彭莎	\N	admin20260515175416444	3	2026051500527|R	2026-05-15 17:54:16.446588	1
168	ECG	李执政	\N	admin20260515175416444	3	2026051500527|R	2026-05-15 17:54:16.447587	1
170	ECG	李志政	\N	admin20260515175435068	3	2026051500525|R	2026-05-15 17:54:35.069964	1
171	ECG	刘江龙	\N	admin20260515175435068	3	2026051500525|R	2026-05-15 17:54:35.070964	1
172	ECG	彭莎	\N	admin20260515175435068	3	2026051500525|R	2026-05-15 17:54:35.071964	1
173	ECG	李执政	\N	admin20260515175435068	3	2026051500525|R	2026-05-15 17:54:35.072964	1
175	ECG	李志政	\N	admin2026051517551875	3	2026051500523|R	2026-05-15 17:55:18.751182	1
176	ECG	刘江龙	\N	admin2026051517551875	3	2026051500523|R	2026-05-15 17:55:18.751182	1
177	ECG	彭莎	\N	admin2026051517551875	3	2026051500523|R	2026-05-15 17:55:18.752182	1
178	ECG	李执政	\N	admin2026051517551875	3	2026051500523|R	2026-05-15 17:55:18.753181	1
180	ECG	李志政	\N	admin20260515175537643	3	2026051500521|R	2026-05-15 17:55:37.644271	1
181	ECG	刘江龙	\N	admin20260515175537643	3	2026051500521|R	2026-05-15 17:55:37.645271	1
182	ECG	彭莎	\N	admin20260515175537643	3	2026051500521|R	2026-05-15 17:55:37.64627	1
183	ECG	李执政	\N	admin20260515175537643	3	2026051500521|R	2026-05-15 17:55:37.64727	1
185	ECG	李志政	\N	admin20260515175555649	3	2026051500519|R	2026-05-15 17:55:55.649675	1
186	ECG	刘江龙	\N	admin20260515175555649	3	2026051500519|R	2026-05-15 17:55:55.650675	1
187	ECG	彭莎	\N	admin20260515175555649	3	2026051500519|R	2026-05-15 17:55:55.651675	1
188	ECG	李执政	\N	admin20260515175555649	3	2026051500519|R	2026-05-15 17:55:55.652675	1
190	ECG	李志政	\N	admin20260515175613246	3	2026051500516|R	2026-05-15 17:56:13.247039	1
191	ECG	刘江龙	\N	admin20260515175613246	3	2026051500516|R	2026-05-15 17:56:13.248039	1
192	ECG	彭莎	\N	admin20260515175613246	3	2026051500516|R	2026-05-15 17:56:13.249039	1
193	ECG	李执政	\N	admin20260515175613246	3	2026051500516|R	2026-05-15 17:56:13.250038	1
195	ECG	李志政	\N	admin202605151756319	3	2026051500513|R	2026-05-15 17:56:31.900046	1
196	ECG	刘江龙	\N	admin202605151756319	3	2026051500513|R	2026-05-15 17:56:31.901045	1
197	ECG	彭莎	\N	admin202605151756319	3	2026051500513|R	2026-05-15 17:56:31.902045	1
198	ECG	李执政	\N	admin202605151756319	3	2026051500513|R	2026-05-15 17:56:31.903045	1
200	ECG	李志政	\N	admin20260515175650331	3	2026051500511|R	2026-05-15 17:56:50.332175	1
201	ECG	刘江龙	\N	admin20260515175650331	3	2026051500511|R	2026-05-15 17:56:50.332175	1
202	ECG	彭莎	\N	admin20260515175650331	3	2026051500511|R	2026-05-15 17:56:50.333175	1
203	ECG	李执政	\N	admin20260515175650331	3	2026051500511|R	2026-05-15 17:56:50.334175	1
205	ECG	李志政	\N	admin2026051517570893	3	2026051500508|R	2026-05-15 17:57:08.931727	1
206	ECG	刘江龙	\N	admin2026051517570893	3	2026051500508|R	2026-05-15 17:57:08.932726	1
207	ECG	彭莎	\N	admin2026051517570893	3	2026051500508|R	2026-05-15 17:57:08.933726	1
208	ECG	李执政	\N	admin2026051517570893	3	2026051500508|R	2026-05-15 17:57:08.934726	1
210	ECG	李志政	\N	admin20260515175728961	3	2026051500506|R	2026-05-15 17:57:28.962279	1
211	ECG	刘江龙	\N	admin20260515175728961	3	2026051500506|R	2026-05-15 17:57:28.964278	1
212	ECG	彭莎	\N	admin20260515175728961	3	2026051500506|R	2026-05-15 17:57:28.965278	1
213	ECG	李执政	\N	admin20260515175728961	3	2026051500506|R	2026-05-15 17:57:28.966278	1
215	ECG	李志政	\N	admin20260515175749372	3	2026051500504|R	2026-05-15 17:57:49.373562	1
216	ECG	刘江龙	\N	admin20260515175749372	3	2026051500504|R	2026-05-15 17:57:49.374562	1
217	ECG	彭莎	\N	admin20260515175749372	3	2026051500504|R	2026-05-15 17:57:49.375561	1
218	ECG	李执政	\N	admin20260515175749372	3	2026051500504|R	2026-05-15 17:57:49.376561	1
220	ECG	李志政	\N	admin20260515175805937	3	2026051500502|R	2026-05-15 17:58:05.938998	1
221	ECG	刘江龙	\N	admin20260515175805937	3	2026051500502|R	2026-05-15 17:58:05.938998	1
222	ECG	彭莎	\N	admin20260515175805937	3	2026051500502|R	2026-05-15 17:58:05.939998	1
223	ECG	李执政	\N	admin20260515175805937	3	2026051500502|R	2026-05-15 17:58:05.940998	1
225	ECG	李志政	\N	admin20260715175900265	3	2026071500001|R	2026-07-15 17:59:00.270871	1
226	ECG	刘江龙	\N	admin20260715175900265	3	2026071500001|R	2026-07-15 17:59:00.27187	1
227	ECG	彭莎	\N	admin20260715175900265	3	2026071500001|R	2026-07-15 17:59:00.27187	1
228	ECG	李执政	\N	admin20260715175900265	3	2026071500001|R	2026-07-15 17:59:00.27287	1
230	ECG	李志政	\N	admin20260728141147725	3	2026072800001|R	2026-07-28 14:11:47.728674	1
231	ECG	刘江龙	\N	admin20260728141147725	3	2026072800001|R	2026-07-28 14:11:47.729674	1
232	ECG	彭莎	\N	admin20260728141147725	3	2026072800001|R	2026-07-28 14:11:47.730674	1
233	ECG	李执政	\N	admin20260728141147725	3	2026072800001|R	2026-07-28 14:11:47.731673	1
235	ECG	李志政	\N	admin20260728160816052	3	2026072800003|R	2026-07-28 16:08:16.054292	1
236	ECG	刘江龙	\N	admin20260728160816052	3	2026072800003|R	2026-07-28 16:08:16.055292	1
237	ECG	彭莎	\N	admin20260728160816052	3	2026072800003|R	2026-07-28 16:08:16.055292	1
238	ECG	李执政	\N	admin20260728160816052	3	2026072800003|R	2026-07-28 16:08:16.056292	1
240	ECG	李志政	\N	admin20260728161935756	3	2026072800004|R	2026-07-28 16:19:35.75777	1
241	ECG	刘江龙	\N	admin20260728161935756	3	2026072800004|R	2026-07-28 16:19:35.75977	1
242	ECG	彭莎	\N	admin20260728161935756	3	2026072800004|R	2026-07-28 16:19:35.76077	1
243	ECG	李执政	\N	admin20260728161935756	3	2026072800004|R	2026-07-28 16:19:35.761769	1
245	ECG	李志政	\N	admin20260811155527301	3	2026060800001|R	2026-08-11 15:55:27.637782	1
246	ECG	刘江龙	\N	admin20260811155527301	3	2026060800001|R	2026-08-11 15:55:27.665773	1
247	ECG	彭莎	\N	admin20260811155527301	3	2026060800001|R	2026-08-11 15:55:27.691765	1
248	ECG	李执政	\N	admin20260811155527301	3	2026060800001|R	2026-08-11 15:55:27.722755	1
\.


--
-- Data for Name: message_type_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.message_type_dict (message_type_code, message_type_name) FROM stdin;
0	Requested
1	Ordered
2	Unconfirmed
3	Confirmed
6	Consultation
7	Other System Information
21	User Information
22	Group Information
\.


--
-- Data for Name: pacemaker_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.pacemaker_dict (serial_no, pacemaker_code, pacemaker_name) FROM stdin;
1	0	Without Pacemaker
2	1	With Pacemaker
3	2	Unspecified
\.


--
-- Data for Name: patient_id_serial; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.patient_id_serial (serial_no, date, queue_serial_number) FROM stdin;
1	2025-09-08 00:00:00	2
2	2025-09-09 00:00:00	2
3	2025-09-22 00:00:00	1
4	2025-09-23 00:00:00	1
5	2025-09-26 00:00:00	3
6	2025-09-28 00:00:00	1
7	2025-10-14 00:00:00	3
8	2025-10-20 00:00:00	1
9	2025-11-11 00:00:00	5
10	2025-11-24 00:00:00	1
11	2025-12-02 00:00:00	1
12	2025-12-03 00:00:00	1
13	2025-12-10 00:00:00	1
14	2025-12-16 00:00:00	3
15	2025-12-17 00:00:00	2
16	2025-12-18 00:00:00	1
17	2025-12-19 00:00:00	1
18	2025-12-23 00:00:00	2
19	2026-01-12 00:00:00	1
20	2026-01-20 00:00:00	1
21	2026-01-30 00:00:00	1
22	2026-02-03 00:00:00	1
23	2026-02-05 00:00:00	1
24	2026-02-08 00:00:00	1
25	2026-02-10 00:00:00	1
26	2026-02-28 00:00:00	1
27	2026-03-04 00:00:00	1
28	2026-03-05 00:00:00	1
29	2026-03-09 00:00:00	1
30	2026-04-07 00:00:00	1
31	2026-04-23 00:00:00	1
32	2026-05-06 00:00:00	1
33	2026-05-13 00:00:00	1
34	2026-05-15 00:00:00	1
35	2026-05-27 00:00:00	1
36	2026-05-28 00:00:00	2
37	2026-06-03 00:00:00	1
38	2026-06-05 00:00:00	1
39	2026-06-08 00:00:00	1
40	2026-06-10 00:00:00	1
41	2026-06-11 00:00:00	1
42	2026-06-15 00:00:00	1
43	2026-06-18 00:00:00	2
44	2026-06-25 00:00:00	1
45	2026-07-02 00:00:00	1
46	2026-07-08 00:00:00	1
47	2026-07-14 00:00:00	1
48	2026-07-15 00:00:00	1
49	2026-07-16 00:00:00	1
50	2026-07-20 00:00:00	1
51	2026-07-23 00:00:00	1
52	2026-07-26 00:00:00	1
53	2026-07-28 00:00:00	4
54	2026-08-05 00:00:00	1
55	2026-08-12 00:00:00	1
56	2026-08-17 00:00:00	1
\.


--
-- Data for Name: patient_info; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.patient_info (patient_id, patient_name, sex, date_of_birth, race, unit, mailing_address, zip_code, phone_number, item_status) FROM stdin;
DEMOTest	DEMOTest	M	2000-12-30 00:00:00	UNKNOWN	\N	\N	\N	\N	1
202509080001	航天测试	M	2000-02-08 10:33:47	UNKNOWN	\N	\N	\N	\N	1
202509080002	航天测试	M	2000-09-08 10:35:50	UNKNOWN	\N	\N	\N	\N	1
202509090000	地方	M	\N	UNKNOWN	\N	\N	\N	\N	1
202509090001	书写	M	2000-02-09 10:44:17	UNKNOWN	\N	\N	\N	\N	1
202512090002	\N	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603300000	赵文惠	F	\N	UNKNOWN	\N	\N	\N	\N	1
202601210004	\N	F	\N	UNKNOWN	\N	\N	\N	\N	1
202601210000	测试	F	\N	UNKNOWN	\N	\N	\N	\N	1
202509220001	01	M	2025-06-03 16:55:22	UNKNOWN	\N	\N	\N	\N	1
202602020000	csj	F	\N	UNKNOWN	\N	\N	\N	\N	1
202602030001	李腊珍	F	\N	UNKNOWN	\N	\N	\N	\N	1
202602030002	彭卫国	M	\N	UNKNOWN	\N	\N	\N	\N	1
202509260000	测试	M	2000-09-26 10:36:33	UNKNOWN	\N	\N	\N	\N	1
202509260001	122	M	2010-03-05 14:24:10	UNKNOWN	\N	\N	\N	\N	1
202509260002	02	M	2025-09-02 14:43:37	UNKNOWN	\N	\N	\N	\N	1
202602110000	李细罗	M	\N	UNKNOWN	\N	\N	\N	\N	1
202510140001	^sb	M	2020-07-01 09:31:29	UNKNOWN	\N	\N	\N	\N	1
202510140002	^sb	M	2020-10-14 09:32:38	UNKNOWN	\N	\N	\N	\N	1
202510140003	^hgvb	M	2019-06-20 09:35:14	UNKNOWN	\N	\N	\N	\N	1
202602250000	刘学文	F	\N	UNKNOWN	\N	\N	\N	\N	1
202602250001	李睦中	M	\N	UNKNOWN	\N	\N	\N	\N	1
202602250002	张金初	M	\N	UNKNOWN	\N	\N	\N	\N	1
202602250003	李立新	M	\N	UNKNOWN	\N	\N	\N	\N	1
202602260000	陈冬山	M	\N	UNKNOWN	\N	\N	\N	\N	1
202511110001	测试	M	\N	UNKNOWN	\N	\N	\N	\N	1
202511110002	测试	M	\N	UNKNOWN	\N	\N	\N	\N	1
202511110003	测试	M	\N	UNKNOWN	\N	\N	\N	\N	1
202511110004	测试	M	\N	UNKNOWN	\N	\N	\N	\N	1
202602270000	周锡仁	M	\N	UNKNOWN	\N	\N	\N	\N	1
202602270001	魏忠亮	M	\N	UNKNOWN	\N	\N	\N	\N	1
202602270002	江赛军	F	\N	UNKNOWN	\N	\N	\N	\N	1
202602270004	江赛军	F	\N	UNKNOWN	\N	\N	\N	\N	1
202602270006	李薇薇	F	\N	UNKNOWN	\N	\N	\N	\N	1
202512160001	测试	M	\N	UNKNOWN	\N	\N	\N	\N	1
202512160002	测试	M	\N	UNKNOWN	\N	\N	\N	\N	1
202512160003	测试	M	\N	UNKNOWN	\N	\N	\N	\N	1
202602270007	曹月稠	F	\N	UNKNOWN	\N	\N	\N	\N	1
202602280000	张艳	F	\N	UNKNOWN	\N	\N	\N	\N	1
202602280001	田飞跃	M	\N	UNKNOWN	\N	\N	\N	\N	1
202512230001	1111	M	\N	UNKNOWN	\N	\N	\N	\N	1
202512230002	111	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603010000	马骥腾	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603050002	卜卡	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603060001	戴永富	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603090001	童立娥	F	\N	UNKNOWN	\N	\N	\N	\N	1
202603090002	姜平安	M	\N	UNKNOWN	\N	\N	\N	\N	1
202602080001	\N	M	\N	\N	\N	\N	\N	\N	1
202603090003	李勇	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603100000	王梦良	F	\N	UNKNOWN	\N	\N	\N	\N	1
202603100001	罗雪华	F	\N	UNKNOWN	\N	\N	\N	\N	1
202605130001	sfdasdasd	M	\N	UNKNOWN	\N	\N	\N	\N	1
202605150000	1	M	\N	UNKNOWN	\N	\N	\N	\N	1
202605200000	王宾吾	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603130000	曾桂辉	F	\N	UNKNOWN	\N	\N	\N	\N	1
202603130001	夏长青	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603130002	郭正贤	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603160000	曹国钦	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603180000	张菊香	F	\N	UNKNOWN	\N	\N	\N	\N	1
202603180001	胡耀珍	F	\N	UNKNOWN	\N	\N	\N	\N	1
202603180002	钟冬林	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603230000	晏应安	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603230001	刘京球	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603250000	叶佑雄	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603260000	曹正元	F	\N	UNKNOWN	\N	\N	\N	\N	1
202603260001	曹正元	F	\N	UNKNOWN	\N	\N	\N	\N	1
202603270000	熊秋英	F	\N	UNKNOWN	\N	\N	\N	\N	1
202603270001	周少波	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603270002	潘玲	F	\N	UNKNOWN	\N	\N	\N	\N	1
202603310000	曹小满	F	\N	UNKNOWN	\N	\N	\N	\N	1
202603310001	曾范强	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603310002	曾静	M	\N	UNKNOWN	\N	\N	\N	\N	1
202604090001	刘华	F	\N	UNKNOWN	\N	\N	\N	\N	1
202603310003	测试	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604020000	金爱兵	M	\N	UNKNOWN	\N	\N	\N	\N	1
202604020001	龚卫兵	M	\N	UNKNOWN	\N	\N	\N	\N	1
202604030000	石浩文	M	\N	UNKNOWN	\N	\N	\N	\N	1
202604090000	杨彩云	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604040000	唐满英	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604040001	张建文	M	\N	UNKNOWN	\N	\N	\N	\N	1
202604040002	汤	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604070000	匡中华	M	\N	UNKNOWN	\N	\N	\N	\N	1
202604070001	彭卫莲	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604080000	孙国军	M	\N	UNKNOWN	\N	\N	\N	\N	1
202604090002	肖霄	M	\N	UNKNOWN	\N	\N	\N	\N	1
202604090003	胡跃忠	M	\N	UNKNOWN	\N	\N	\N	\N	1
202604090004	刘玉君	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604100000	李慧云	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604150000	莫竹峰	M	\N	UNKNOWN	\N	\N	\N	\N	1
202604150001	黄燕纯	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604170000	曾春元	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604200000	贾伟乐	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604220000	刘小平	F	\N	UNKNOWN	\N	\N	\N	\N	1
202605280000	1	M	\N	UNKNOWN	\N	\N	\N	\N	1
202605280001	2	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603110001	刘淑芳	F	\N	UNKNOWN	\N	\N	\N	\N	1
202605200002	王宾吾	M	\N	UNKNOWN	\N	\N	\N	\N	1
202605200004	田勇	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607280003	123	M	\N	UNKNOWN	\N	\N	\N	\N	1
202605200008	李锐	M	\N	UNKNOWN	\N	\N	\N	\N	1
202605200007	李锐	M	\N	UNKNOWN	\N	\N	\N	\N	1
202511170000	顾新华	M	\N	UNKNOWN	\N	\N	\N	\N	1
202511170001	顾新华	M	\N	UNKNOWN	\N	\N	\N	\N	1
202511170002	顾新华	M	\N	UNKNOWN	\N	\N	\N	\N	1
202606100000	1	M	\N	UNKNOWN	\N	\N	\N	\N	1
202606050000	张守强	M	1974-09-21 00:00:00	UNKNOWN	\N	\N	\N	\N	1
202606050001	张守强	M	1974-09-21 00:00:00	UNKNOWN	\N	\N	\N	\N	1
202606050002	张守强	M	1974-09-21 00:00:00	UNKNOWN	\N	\N	\N	\N	1
202606050003	张守强	M	1974-09-21 00:00:00	UNKNOWN	\N	\N	\N	\N	1
202601290002	彭春娇	F	\N	UNKNOWN	\N	\N	\N	\N	1
202605200005	刘明双	M	\N	UNKNOWN	\N	\N	\N	\N	1
202605200006	刘明双	M	\N	UNKNOWN	\N	\N	\N	\N	1
202606180000	11	M	\N	UNKNOWN	\N	\N	\N	\N	1
202606180001	11	M	\N	UNKNOWN	\N	\N	\N	\N	1
202606180002	11	M	\N	UNKNOWN	\N	\N	\N	\N	1
202603030000	黄桂英	F	\N	UNKNOWN	\N	\N	\N	\N	1
202607140003	彭鹤琴	F	\N	UNKNOWN	\N	\N	\N	\N	1
202607140004	彭鹤琴	F	\N	UNKNOWN	\N	\N	\N	\N	1
531859	冯子英	M	\N	UNKNOWN	\N	\N	\N	\N	1
1502461	刘敏	F	\N	UNKNOWN	\N	\N	\N	\N	1
1515814	傅德昌	M	\N	UNKNOWN	\N	\N	\N	\N	1
1509990	刘明利	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607140000	Sofia	F	\N	UNKNOWN	\N	\N	\N	\N	1
202607140001	吴东	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607150000	蔡为	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607150002	彭程	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607210005	秦天	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607210004	秦天	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240000	欧阳鑫	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240001	孙斐	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240002	孙斐	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240003	王宇轩	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240004	王宇轩	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240005	李泽轩	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240006	孙斐	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240007	胡家豪	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240008	胡家豪	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240009	庄子诺	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240010	石忠仁	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240011	石忠仁	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240012	符宇辉	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607240013	符宇辉	M	\N	UNKNOWN	\N	\N	\N	\N	1
202607280001	刘芳	F	\N	UNKNOWN	\N	\N	\N	\N	1
202607280002	刘芳	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604160000	龙莉晖	F	\N	UNKNOWN	\N	\N	\N	\N	1
202604160001	龙莉晖	F	\N	UNKNOWN	\N	\N	\N	\N	1
202410300000	李史进	M	\N	UNKNOWN	\N	\N	\N	\N	1
\.


--
-- Data for Name: patient_source_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.patient_source_dict (serial_no, patient_source_code, patient_source_name) FROM stdin;
1	2	Outpatient
2	1	Inpatient
3	3	Physical Exam
\.


--
-- Data for Name: pressure_unit_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.pressure_unit_dict (serial_no, unit_code, pressure_unit_name, is_default) FROM stdin;
2	pa	kPa	0
1	mmHg	mmHg	1
\.


--
-- Data for Name: print_status_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.print_status_dict (serial_no, print_code, print_name) FROM stdin;
1	UNPRINTED	Unprinted
2	PRINTED	Printed
\.


--
-- Data for Name: race_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.race_dict (serial_no, race_name, race_flag) FROM stdin;
1	Unknown	UNKNOWN
2	Oriental	ORIENTAL
3	Caucasian	CAUCASIAN
4	Black	BLACK
5	Indian	INDIAN
6	Mongolian	MONGOLIAN
7	Hispanic	HISPANIC
8	Asian	ASIAN
9	Pacific	PACIFIC
10	Others	OTHER
11	Unspecified	UNSPECIFIED
12	Amerindian	AMERINDIAN
13	Eskimo	ESKIMO
14	Hawaiian	HAWAIIAN
15	Chinese	CHINESE
16	Malay	MALAY
\.


--
-- Data for Name: reportformat_info; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.reportformat_info (reportformat, memo) FROM stdin;
0	\N
\.


--
-- Data for Name: req_dept_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.req_dept_dict (serial_no, dept_code, dept_name, is_valid) FROM stdin;
1	1	心血管内科一病室	1
2	2	心血管内科一病区	1
3	3	心血管内科三病区	1
4	4	心血管内科二病区	1
5	5	心内二	1
6	6	心内科一病区	1
7	7	心内科二病区	1
8	8	心血管内科二病室	1
9	9	心血管内科门诊	1
\.


--
-- Data for Name: right_class; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.right_class (serial_no, class_id, class_name, is_valid, description) FROM stdin;
1	1	Order Type	1	Default
2	2	Exam Type	1	Default
3	3	Diagnosis Type	1	Default
4	4	View Type	1	Default
5	5	Search Type	1	Default
6	6	System Setting Type	1	Default
7	7	Data Management Type	1	Default
8	8	Cancellation Type	1	Default
\.


--
-- Data for Name: right_detail; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.right_detail (serial_no, right_id, class_id, right_name, is_valid, description) FROM stdin;
1	1	1	Order	1	Default
2	2	1	Modify Order	1	Default
3	3	1	Print Return Receipt	1	Default
4	4	2	Examination	1	Default
5	5	2	Upload To Server	1	Default
6	6	2	Manual Matching	1	Default
7	19	3	Primary Diagnosis	1	Default
8	7	3	Medium Diagnosis	1	Default
9	20	3	High Diagnosis	1	Default
10	8	4	View	1	Default
11	9	4	Print Report	1	Default
12	11	5	Requested	1	Default
13	12	5	Ordered	1	Default
14	13	5	Examined	1	Default
15	14	5	All Lists	1	Default
16	23	5	Consultation List	1	Default
17	24	6	System Setting	1	Default
18	25	6	Examination Department and Device Management	1	Default
19	26	6	Examination Type and Item Management	1	Default
20	27	6	Integration Setting	1	Default
21	28	6	Data Maintenance Setting	1	Default
22	29	6	Product Information Management	1	Default
23	30	6	Client Management	1	Default
24	16	6	Role Management	1	Default
25	17	6	User Management	1	Default
26	31	7	Import	1	Default
27	10	7	Export	1	Default
28	18	7	Management Statistics	1	Default
29	32	7	R&D Statistics	1	Default
30	34	7	Monitoring	1	Default
31	33	7	Educational Patient Records	1	Default
32	21	8	Cancelled Order	1	Default
33	22	8	Cancelled Examination	1	Default
\.


--
-- Data for Name: right_of_role; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.right_of_role (role_class_id, right_id, dept_code) FROM stdin;
1	1	1
1	8	1
1	2	1
1	5	1
1	6	1
1	12	1
1	14	1
1	4	1
2	7	1
2	8	1
2	2	1
2	33	1
2	14	1
2	32	1
2	18	1
3	9	1
3	14	1
4	24	1
5	12	1
5	14	1
5	31	1
5	10	1
5	21	1
5	22	1
\.


--
-- Data for Name: role_class; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.role_class (class_id, class_name, is_valid, description) FROM stdin;
1	Exam.	1	
2	Diagnose	1	
3	Print	1	
4	System Setting	1	
5	Hospital Administrator	1	
\.


--
-- Data for Name: role_of_user; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.role_of_user (user_id, class_id) FROM stdin;
ECG	1
ECG	2
ECG	3
ECG	4
ECG	5
彭莎	1
李志政	1
刘江龙	1
李执政	2
\.


--
-- Data for Name: severity_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.severity_dict (serial_no, severity_code, severity_name) FROM stdin;
1	POSTIVECRITICAL	Positive Critical
2	POSTIVEDUBIOUS	Positive Dubious
3	POSTIVE	POSTIVE
4	NORMAL	NORMAL
5	UNKNOWN	Indistinguishable
\.


--
-- Data for Name: sex_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.sex_dict (serial_no, sex_name, sex_flag) FROM stdin;
1	Male	M
2	Female	F
3	Unknown	O
\.


--
-- Data for Name: upload_status_dict; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.upload_status_dict (serial_no, upload_code, upload_name) FROM stdin;
1	UNUPLOADED	Nonupload
2	UPLOADED	Upload
\.


--
-- Data for Name: users; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.users (user_id, user_pwd, user_name, electronic_signature, private_key, public_key, user_dept, user_status, create_date, datetime_stamp, usercertid) FROM stdin;
ECG	0CB215F8BCDEA3A2330EA2146EE3C9F9		\N	\N	\N	1	0	2025-09-04 13:45:19.656	\N	\N
彭莎	D41D8CD98F00B204E9800998ECF8427E	彭莎	\\x	\N	\N	\N	0	2026-05-15 11:36:12	\N	\N
李志政	D41D8CD98F00B204E9800998ECF8427E	李志政	\\x	\N	\N	\N	0	2026-05-15 14:12:01	\N	\N
刘江龙	D41D8CD98F00B204E9800998ECF8427E	刘江龙	\\x	\N	\N	\N	0	2026-05-15 14:15:30	\N	\N
李执政	D41D8CD98F00B204E9800998ECF8427E	李执政	\\x	\N	\N	\N	0	2026-05-15 14:15:59	\N	\N
\.


--
-- Data for Name: version_info; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.version_info (version, memo) FROM stdin;
1.25	\N
\.


--
-- Name: client_dict_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.client_dict_serial_no_seq', 1, false);


--
-- Name: collection_type_dict_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.collection_type_dict_serial_no_seq', 6, true);


--
-- Name: consult_exam_id_of_users_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.consult_exam_id_of_users_serial_no_seq', 1, false);


--
-- Name: dept_level_relation_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.dept_level_relation_serial_no_seq', 1, false);


--
-- Name: exam_appoints_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_appoints_id_seq', 1, false);


--
-- Name: exam_collect_data_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_collect_data_serial_no_seq', 1, false);


--
-- Name: exam_diagnosis_history_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_diagnosis_history_serial_no_seq', 93, true);


--
-- Name: exam_disable_history_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_disable_history_serial_no_seq', 1, false);


--
-- Name: exam_download_history_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_download_history_serial_no_seq', 1, false);


--
-- Name: exam_export_history_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_export_history_serial_no_seq', 201, true);


--
-- Name: exam_id_serial_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_id_serial_serial_no_seq', 43, true);


--
-- Name: exam_manually_match_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_manually_match_serial_no_seq', 1, false);


--
-- Name: exam_master_item_data_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_master_item_data_serial_no_seq', 1700, true);


--
-- Name: exam_measure_history_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_measure_history_serial_no_seq', 79, true);


--
-- Name: exam_patient_history_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_patient_history_serial_no_seq', 137, true);


--
-- Name: exam_print_history_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_print_history_serial_no_seq', 17, true);


--
-- Name: exam_reading_history_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_reading_history_serial_no_seq', 210, true);


--
-- Name: exam_reason_history_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_reason_history_serial_no_seq', 4, true);


--
-- Name: exam_savereport_history_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_savereport_history_serial_no_seq', 51, true);


--
-- Name: exam_upload_history_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exam_upload_history_serial_no_seq', 1, false);


--
-- Name: exercise_ecg_code_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.exercise_ecg_code_id_seq', 1, false);


--
-- Name: media_dict_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.media_dict_id_seq', 1, false);


--
-- Name: message_records_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.message_records_serial_no_seq', 248, true);


--
-- Name: patient_id_serial_serial_no_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.patient_id_serial_serial_no_seq', 56, true);


--
-- Name: role_class_class_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.role_class_class_id_seq', 1, false);


--
-- Name: collection_type_dict COLLECTION_TYPE_DICT_PKEY; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.collection_type_dict
    ADD CONSTRAINT "COLLECTION_TYPE_DICT_PKEY" PRIMARY KEY (serial_no);


--
-- Name: added_right_of_user pk_added_right_of_user; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.added_right_of_user
    ADD CONSTRAINT pk_added_right_of_user PRIMARY KEY (user_id, right_id);


--
-- Name: age_unit_dict pk_age_unit_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.age_unit_dict
    ADD CONSTRAINT pk_age_unit_dict PRIMARY KEY (unit_code);


--
-- Name: body_height_unit_dict pk_body_height_unit_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.body_height_unit_dict
    ADD CONSTRAINT pk_body_height_unit_dict PRIMARY KEY (unit_code);


--
-- Name: body_weight_unit_dict pk_body_weight_unit_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.body_weight_unit_dict
    ADD CONSTRAINT pk_body_weight_unit_dict PRIMARY KEY (unit_code);


--
-- Name: call_status_dict pk_call_status_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.call_status_dict
    ADD CONSTRAINT pk_call_status_dict PRIMARY KEY (call_code);


--
-- Name: change_status_dict pk_change_status_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.change_status_dict
    ADD CONSTRAINT pk_change_status_dict PRIMARY KEY (change_code);


--
-- Name: client_dict pk_client_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.client_dict
    ADD CONSTRAINT pk_client_dict PRIMARY KEY (serial_no);


--
-- Name: consult_exam_id_of_users pk_consult_exam_id_of_users; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.consult_exam_id_of_users
    ADD CONSTRAINT pk_consult_exam_id_of_users PRIMARY KEY (serial_no);


--
-- Name: consultation_status_dict pk_consultation_status_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.consultation_status_dict
    ADD CONSTRAINT pk_consultation_status_dict PRIMARY KEY (consultation_code);


--
-- Name: currency_unit_dict pk_currency_unit_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.currency_unit_dict
    ADD CONSTRAINT pk_currency_unit_dict PRIMARY KEY (unit_code);


--
-- Name: custom_title pk_custom_title; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.custom_title
    ADD CONSTRAINT pk_custom_title PRIMARY KEY (custom_title_code);


--
-- Name: dept_dict pk_dept_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_dict
    ADD CONSTRAINT pk_dept_dict PRIMARY KEY (dept_code);


--
-- Name: dept_exam_item_dict pk_dept_exam_item_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_exam_item_dict
    ADD CONSTRAINT pk_dept_exam_item_dict PRIMARY KEY (dept_code, exam_class_code, exam_item_code);


--
-- Name: dept_level_relation pk_dept_level_relation; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_level_relation
    ADD CONSTRAINT pk_dept_level_relation PRIMARY KEY (serial_no);


--
-- Name: dept_oi_attr_dict pk_dept_oi_attr_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_oi_attr_dict
    ADD CONSTRAINT pk_dept_oi_attr_dict PRIMARY KEY (oi_attr_code);


--
-- Name: diagsync_status_dict pk_diagsync_status_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.diagsync_status_dict
    ADD CONSTRAINT pk_diagsync_status_dict PRIMARY KEY (diagsync_code);


--
-- Name: ecg_devices_dict pk_ecg_devices_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.ecg_devices_dict
    ADD CONSTRAINT pk_ecg_devices_dict PRIMARY KEY (device_id);


--
-- Name: exam_appoints pk_exam_appoints; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT pk_exam_appoints PRIMARY KEY (appoint_id, performed_by, exam_class, exam_item);


--
-- Name: exam_class_dict pk_exam_class_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_class_dict
    ADD CONSTRAINT pk_exam_class_dict PRIMARY KEY (exam_class_code);


--
-- Name: exam_class_item_dict pk_exam_class_item_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_class_item_dict
    ADD CONSTRAINT pk_exam_class_item_dict PRIMARY KEY (exam_class_code, exam_item_code);


--
-- Name: exam_collect_data pk_exam_collect_data; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_collect_data
    ADD CONSTRAINT pk_exam_collect_data PRIMARY KEY (serial_no);


--
-- Name: exam_diagnosis_history pk_exam_diagnosis_history; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_diagnosis_history
    ADD CONSTRAINT pk_exam_diagnosis_history PRIMARY KEY (serial_no);


--
-- Name: exam_disable_history pk_exam_disable_history; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_disable_history
    ADD CONSTRAINT pk_exam_disable_history PRIMARY KEY (serial_no);


--
-- Name: exam_download_history pk_exam_download_history; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_download_history
    ADD CONSTRAINT pk_exam_download_history PRIMARY KEY (serial_no);


--
-- Name: exam_export_history pk_exam_export_history; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_export_history
    ADD CONSTRAINT pk_exam_export_history PRIMARY KEY (serial_no);


--
-- Name: exam_id_serial pk_exam_id_serial; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_id_serial
    ADD CONSTRAINT pk_exam_id_serial PRIMARY KEY (serial_no);


--
-- Name: exam_item_dict pk_exam_item_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_item_dict
    ADD CONSTRAINT pk_exam_item_dict PRIMARY KEY (exam_item_code);


--
-- Name: exam_manually_match pk_exam_manually_match; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_manually_match
    ADD CONSTRAINT pk_exam_manually_match PRIMARY KEY (serial_no);


--
-- Name: exam_master pk_exam_master; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT pk_exam_master PRIMARY KEY (exam_id);


--
-- Name: exam_master_item_data pk_exam_master_item_data; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master_item_data
    ADD CONSTRAINT pk_exam_master_item_data PRIMARY KEY (serial_no);


--
-- Name: exam_measure_history pk_exam_measure_history; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_measure_history
    ADD CONSTRAINT pk_exam_measure_history PRIMARY KEY (serial_no);


--
-- Name: exam_patient_history pk_exam_patient_history; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_patient_history
    ADD CONSTRAINT pk_exam_patient_history PRIMARY KEY (serial_no);


--
-- Name: exam_print_history pk_exam_print_history; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_print_history
    ADD CONSTRAINT pk_exam_print_history PRIMARY KEY (serial_no);


--
-- Name: exam_priority_dict pk_exam_priority_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_priority_dict
    ADD CONSTRAINT pk_exam_priority_dict PRIMARY KEY (priority_code);


--
-- Name: exam_reading_history pk_exam_reading_history; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_reading_history
    ADD CONSTRAINT pk_exam_reading_history PRIMARY KEY (serial_no);


--
-- Name: exam_reason_history pk_exam_reason_history; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_reason_history
    ADD CONSTRAINT pk_exam_reason_history PRIMARY KEY (serial_no);


--
-- Name: exam_result_status_dict pk_exam_result_status_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_result_status_dict
    ADD CONSTRAINT pk_exam_result_status_dict PRIMARY KEY (exam_result_status_code);


--
-- Name: exam_savereport_history pk_exam_savereport_history; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_savereport_history
    ADD CONSTRAINT pk_exam_savereport_history PRIMARY KEY (serial_no);


--
-- Name: exam_upload_history pk_exam_upload_history; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_upload_history
    ADD CONSTRAINT pk_exam_upload_history PRIMARY KEY (serial_no);


--
-- Name: exercise_ecg_code pk_exercise_ecg_code; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exercise_ecg_code
    ADD CONSTRAINT pk_exercise_ecg_code PRIMARY KEY (code);


--
-- Name: export_status_dict pk_export_status_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.export_status_dict
    ADD CONSTRAINT pk_export_status_dict PRIMARY KEY (export_code);


--
-- Name: filedelivery_status_dict pk_filedelivery_status_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.filedelivery_status_dict
    ADD CONSTRAINT pk_filedelivery_status_dict PRIMARY KEY (filedelivery_code);


--
-- Name: in_diagnosing pk_in_diagnosing; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.in_diagnosing
    ADD CONSTRAINT pk_in_diagnosing PRIMARY KEY (exam_id);


--
-- Name: item_status_dict pk_item_status_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.item_status_dict
    ADD CONSTRAINT pk_item_status_dict PRIMARY KEY (status_code);


--
-- Name: key_info pk_key_info; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.key_info
    ADD CONSTRAINT pk_key_info PRIMARY KEY (register_code);


--
-- Name: match_style_dict pk_match_style_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.match_style_dict
    ADD CONSTRAINT pk_match_style_dict PRIMARY KEY (match_style_code);


--
-- Name: media_dict pk_media_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.media_dict
    ADD CONSTRAINT pk_media_dict PRIMARY KEY (id);


--
-- Name: message_group pk_message_group; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_group
    ADD CONSTRAINT pk_message_group PRIMARY KEY (group_id);


--
-- Name: message_group_of_user pk_message_group_of_user; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_group_of_user
    ADD CONSTRAINT pk_message_group_of_user PRIMARY KEY (user_id, group_id);


--
-- Name: message_records pk_message_records; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_records
    ADD CONSTRAINT pk_message_records PRIMARY KEY (serial_no);


--
-- Name: message_type_dict pk_message_type_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_type_dict
    ADD CONSTRAINT pk_message_type_dict PRIMARY KEY (message_type_code);


--
-- Name: pacemaker_dict pk_pacemaker_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.pacemaker_dict
    ADD CONSTRAINT pk_pacemaker_dict PRIMARY KEY (pacemaker_code);


--
-- Name: patient_id_serial pk_patient_id_serial; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.patient_id_serial
    ADD CONSTRAINT pk_patient_id_serial PRIMARY KEY (serial_no);


--
-- Name: patient_info pk_patient_info; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.patient_info
    ADD CONSTRAINT pk_patient_info PRIMARY KEY (patient_id);


--
-- Name: patient_source_dict pk_patient_source_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.patient_source_dict
    ADD CONSTRAINT pk_patient_source_dict PRIMARY KEY (patient_source_code);


--
-- Name: pressure_unit_dict pk_pressure_unit_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.pressure_unit_dict
    ADD CONSTRAINT pk_pressure_unit_dict PRIMARY KEY (unit_code);


--
-- Name: print_status_dict pk_print_status_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.print_status_dict
    ADD CONSTRAINT pk_print_status_dict PRIMARY KEY (print_code);


--
-- Name: race_dict pk_race_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.race_dict
    ADD CONSTRAINT pk_race_dict PRIMARY KEY (race_flag);


--
-- Name: reportformat_info pk_reportformat_info; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.reportformat_info
    ADD CONSTRAINT pk_reportformat_info PRIMARY KEY (reportformat);


--
-- Name: req_dept_dict pk_req_dept_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.req_dept_dict
    ADD CONSTRAINT pk_req_dept_dict PRIMARY KEY (dept_code);


--
-- Name: right_class pk_right_class; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.right_class
    ADD CONSTRAINT pk_right_class PRIMARY KEY (class_id);


--
-- Name: right_detail pk_right_detail; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.right_detail
    ADD CONSTRAINT pk_right_detail PRIMARY KEY (right_id);


--
-- Name: right_of_role pk_right_of_role; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.right_of_role
    ADD CONSTRAINT pk_right_of_role PRIMARY KEY (role_class_id, right_id, dept_code);


--
-- Name: role_class pk_role_class; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.role_class
    ADD CONSTRAINT pk_role_class PRIMARY KEY (class_id);


--
-- Name: role_of_user pk_role_of_user; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.role_of_user
    ADD CONSTRAINT pk_role_of_user PRIMARY KEY (user_id, class_id);


--
-- Name: severity_dict pk_severity_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.severity_dict
    ADD CONSTRAINT pk_severity_dict PRIMARY KEY (severity_code);


--
-- Name: sex_dict pk_sex_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.sex_dict
    ADD CONSTRAINT pk_sex_dict PRIMARY KEY (sex_flag);


--
-- Name: upload_status_dict pk_upload_status_dict; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.upload_status_dict
    ADD CONSTRAINT pk_upload_status_dict PRIMARY KEY (upload_code);


--
-- Name: users pk_users; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.users
    ADD CONSTRAINT pk_users PRIMARY KEY (user_id);


--
-- Name: version_info pk_version_info; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.version_info
    ADD CONSTRAINT pk_version_info PRIMARY KEY (version);


--
-- Name: added_right_of_user fk_added_right_of_user_right_detail; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.added_right_of_user
    ADD CONSTRAINT fk_added_right_of_user_right_detail FOREIGN KEY (right_id) REFERENCES public.right_detail(right_id);


--
-- Name: added_right_of_user fk_added_right_of_user_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.added_right_of_user
    ADD CONSTRAINT fk_added_right_of_user_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: consult_exam_id_of_users fk_consult_exam_id_of_users_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.consult_exam_id_of_users
    ADD CONSTRAINT fk_consult_exam_id_of_users_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: consult_exam_id_of_users fk_consult_exam_id_of_users_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.consult_exam_id_of_users
    ADD CONSTRAINT fk_consult_exam_id_of_users_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: dept_dict fk_dept_dict_dept_oi_attr_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_dict
    ADD CONSTRAINT fk_dept_dict_dept_oi_attr_dict FOREIGN KEY (outp_or_inp) REFERENCES public.dept_oi_attr_dict(oi_attr_code);


--
-- Name: dept_dict fk_dept_dict_item_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_dict
    ADD CONSTRAINT fk_dept_dict_item_status_dict FOREIGN KEY (item_status) REFERENCES public.item_status_dict(status_code);


--
-- Name: dept_exam_item_dict fk_dept_exam_item_dict_dept_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_exam_item_dict
    ADD CONSTRAINT fk_dept_exam_item_dict_dept_dict FOREIGN KEY (dept_code) REFERENCES public.dept_dict(dept_code);


--
-- Name: dept_exam_item_dict fk_dept_exam_item_dict_exam_class_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_exam_item_dict
    ADD CONSTRAINT fk_dept_exam_item_dict_exam_class_dict FOREIGN KEY (exam_class_code) REFERENCES public.exam_class_dict(exam_class_code);


--
-- Name: dept_exam_item_dict fk_dept_exam_item_dict_exam_item_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_exam_item_dict
    ADD CONSTRAINT fk_dept_exam_item_dict_exam_item_dict FOREIGN KEY (exam_item_code) REFERENCES public.exam_item_dict(exam_item_code);


--
-- Name: dept_level_relation fk_dept_level_relation_current_dept_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_level_relation
    ADD CONSTRAINT fk_dept_level_relation_current_dept_dict FOREIGN KEY (current_dept_code) REFERENCES public.dept_dict(dept_code);


--
-- Name: dept_level_relation fk_dept_level_relation_upper_dept_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.dept_level_relation
    ADD CONSTRAINT fk_dept_level_relation_upper_dept_dict FOREIGN KEY (upper_dept_code) REFERENCES public.dept_dict(dept_code);


--
-- Name: ecg_devices_dict fk_ecg_devices_dict_dept_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.ecg_devices_dict
    ADD CONSTRAINT fk_ecg_devices_dict_dept_dict FOREIGN KEY (dept_code) REFERENCES public.dept_dict(dept_code);


--
-- Name: ecg_devices_dict fk_ecg_devices_dict_item_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.ecg_devices_dict
    ADD CONSTRAINT fk_ecg_devices_dict_item_status_dict FOREIGN KEY (item_status) REFERENCES public.item_status_dict(status_code);


--
-- Name: exam_appoints fk_exam_appoints_age_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_age_unit_dict FOREIGN KEY (age_unit) REFERENCES public.age_unit_dict(unit_code);


--
-- Name: exam_appoints fk_exam_appoints_body_height_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_body_height_unit_dict FOREIGN KEY (body_height_unit) REFERENCES public.body_height_unit_dict(unit_code);


--
-- Name: exam_appoints fk_exam_appoints_body_weight_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_body_weight_unit_dict FOREIGN KEY (body_weight_unit) REFERENCES public.body_weight_unit_dict(unit_code);


--
-- Name: exam_appoints fk_exam_appoints_currency_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_currency_unit_dict FOREIGN KEY (currency_unit) REFERENCES public.currency_unit_dict(unit_code);


--
-- Name: exam_appoints fk_exam_appoints_dept_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_dept_dict FOREIGN KEY (performed_by) REFERENCES public.dept_dict(dept_code);


--
-- Name: exam_appoints fk_exam_appoints_exam_class_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_exam_class_dict FOREIGN KEY (exam_class) REFERENCES public.exam_class_dict(exam_class_code);


--
-- Name: exam_appoints fk_exam_appoints_exam_item_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_exam_item_dict FOREIGN KEY (exam_item) REFERENCES public.exam_item_dict(exam_item_code);


--
-- Name: exam_appoints fk_exam_appoints_exam_priority_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_exam_priority_dict FOREIGN KEY (priority) REFERENCES public.exam_priority_dict(priority_code);


--
-- Name: exam_appoints fk_exam_appoints_exam_result_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_exam_result_status_dict FOREIGN KEY (result_status) REFERENCES public.exam_result_status_dict(exam_result_status_code);


--
-- Name: exam_appoints fk_exam_appoints_patient_source_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_patient_source_dict FOREIGN KEY (patient_source) REFERENCES public.patient_source_dict(patient_source_code);


--
-- Name: exam_appoints fk_exam_appoints_pressure_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_pressure_unit_dict FOREIGN KEY (pressure_unit) REFERENCES public.pressure_unit_dict(unit_code);


--
-- Name: exam_appoints fk_exam_appoints_race_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_race_dict FOREIGN KEY (race) REFERENCES public.race_dict(race_flag);


--
-- Name: exam_appoints fk_exam_appoints_req_dept_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_req_dept_dict FOREIGN KEY (req_dept) REFERENCES public.req_dept_dict(dept_code);


--
-- Name: exam_appoints fk_exam_appoints_sex_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_appoints
    ADD CONSTRAINT fk_exam_appoints_sex_dict FOREIGN KEY (sex) REFERENCES public.sex_dict(sex_flag);


--
-- Name: exam_class_dict fk_exam_class_dict_item_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_class_dict
    ADD CONSTRAINT fk_exam_class_dict_item_status_dict FOREIGN KEY (item_status) REFERENCES public.item_status_dict(status_code);


--
-- Name: exam_class_item_dict fk_exam_class_item_dict_exam_class_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_class_item_dict
    ADD CONSTRAINT fk_exam_class_item_dict_exam_class_dict FOREIGN KEY (exam_class_code) REFERENCES public.exam_class_dict(exam_class_code);


--
-- Name: exam_class_item_dict fk_exam_class_item_dict_exam_item_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_class_item_dict
    ADD CONSTRAINT fk_exam_class_item_dict_exam_item_dict FOREIGN KEY (exam_item_code) REFERENCES public.exam_item_dict(exam_item_code);


--
-- Name: exam_diagnosis_history fk_exam_diagnosis_history_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_diagnosis_history
    ADD CONSTRAINT fk_exam_diagnosis_history_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: exam_diagnosis_history fk_exam_diagnosis_history_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_diagnosis_history
    ADD CONSTRAINT fk_exam_diagnosis_history_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: exam_disable_history fk_exam_disable_history_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_disable_history
    ADD CONSTRAINT fk_exam_disable_history_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: exam_disable_history fk_exam_disable_history_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_disable_history
    ADD CONSTRAINT fk_exam_disable_history_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: exam_download_history fk_exam_download_history_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_download_history
    ADD CONSTRAINT fk_exam_download_history_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: exam_download_history fk_exam_download_history_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_download_history
    ADD CONSTRAINT fk_exam_download_history_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: exam_export_history fk_exam_export_history_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_export_history
    ADD CONSTRAINT fk_exam_export_history_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: exam_export_history fk_exam_export_history_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_export_history
    ADD CONSTRAINT fk_exam_export_history_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: exam_item_dict fk_exam_item_dict_currency_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_item_dict
    ADD CONSTRAINT fk_exam_item_dict_currency_unit_dict FOREIGN KEY (currency_unit) REFERENCES public.currency_unit_dict(unit_code);


--
-- Name: exam_item_dict fk_exam_item_dict_item_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_item_dict
    ADD CONSTRAINT fk_exam_item_dict_item_status_dict FOREIGN KEY (item_status) REFERENCES public.item_status_dict(status_code);


--
-- Name: exam_manually_match fk_exam_manually_match_age_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_manually_match
    ADD CONSTRAINT fk_exam_manually_match_age_unit_dict FOREIGN KEY (age_unit) REFERENCES public.age_unit_dict(unit_code);


--
-- Name: exam_manually_match fk_exam_manually_match_dept_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_manually_match
    ADD CONSTRAINT fk_exam_manually_match_dept_dict FOREIGN KEY (performed_by) REFERENCES public.dept_dict(dept_code);


--
-- Name: exam_manually_match fk_exam_manually_match_ecg_devices_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_manually_match
    ADD CONSTRAINT fk_exam_manually_match_ecg_devices_dict FOREIGN KEY (device_id) REFERENCES public.ecg_devices_dict(device_id);


--
-- Name: exam_manually_match fk_exam_manually_match_exam_class_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_manually_match
    ADD CONSTRAINT fk_exam_manually_match_exam_class_dict FOREIGN KEY (exam_class) REFERENCES public.exam_class_dict(exam_class_code);


--
-- Name: exam_manually_match fk_exam_manually_match_exam_item_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_manually_match
    ADD CONSTRAINT fk_exam_manually_match_exam_item_dict FOREIGN KEY (exam_item) REFERENCES public.exam_item_dict(exam_item_code);


--
-- Name: exam_manually_match fk_exam_manually_match_exam_result_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_manually_match
    ADD CONSTRAINT fk_exam_manually_match_exam_result_status_dict FOREIGN KEY (result_status) REFERENCES public.exam_result_status_dict(exam_result_status_code);


--
-- Name: exam_manually_match fk_exam_manually_match_sex_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_manually_match
    ADD CONSTRAINT fk_exam_manually_match_sex_dict FOREIGN KEY (sex) REFERENCES public.sex_dict(sex_flag);


--
-- Name: exam_master fk_exam_master_age_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_age_unit_dict FOREIGN KEY (age_unit) REFERENCES public.age_unit_dict(unit_code);


--
-- Name: exam_record_collection fk_exam_master_age_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_age_unit_dict FOREIGN KEY (age_unit) REFERENCES public.age_unit_dict(unit_code);


--
-- Name: exam_master fk_exam_master_body_height_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_body_height_unit_dict FOREIGN KEY (body_height_unit) REFERENCES public.body_height_unit_dict(unit_code);


--
-- Name: exam_record_collection fk_exam_master_body_height_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_body_height_unit_dict FOREIGN KEY (body_height_unit) REFERENCES public.body_height_unit_dict(unit_code);


--
-- Name: exam_master fk_exam_master_body_weight_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_body_weight_unit_dict FOREIGN KEY (body_weight_unit) REFERENCES public.body_weight_unit_dict(unit_code);


--
-- Name: exam_record_collection fk_exam_master_body_weight_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_body_weight_unit_dict FOREIGN KEY (body_weight_unit) REFERENCES public.body_weight_unit_dict(unit_code);


--
-- Name: exam_master fk_exam_master_call_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_call_status_dict FOREIGN KEY (call_status) REFERENCES public.call_status_dict(call_code);


--
-- Name: exam_record_collection fk_exam_master_call_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_call_status_dict FOREIGN KEY (call_status) REFERENCES public.call_status_dict(call_code);


--
-- Name: exam_master fk_exam_master_change_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_change_status_dict FOREIGN KEY (change_status) REFERENCES public.change_status_dict(change_code);


--
-- Name: exam_record_collection fk_exam_master_change_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_change_status_dict FOREIGN KEY (change_status) REFERENCES public.change_status_dict(change_code);


--
-- Name: exam_master fk_exam_master_consultation_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_consultation_status_dict FOREIGN KEY (consultation_status) REFERENCES public.consultation_status_dict(consultation_code);


--
-- Name: exam_record_collection fk_exam_master_consultation_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_consultation_status_dict FOREIGN KEY (consultation_status) REFERENCES public.consultation_status_dict(consultation_code);


--
-- Name: exam_master fk_exam_master_currency_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_currency_unit_dict FOREIGN KEY (currency_unit) REFERENCES public.currency_unit_dict(unit_code);


--
-- Name: exam_record_collection fk_exam_master_currency_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_currency_unit_dict FOREIGN KEY (currency_unit) REFERENCES public.currency_unit_dict(unit_code);


--
-- Name: exam_master fk_exam_master_dept_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_dept_dict FOREIGN KEY (performed_by) REFERENCES public.dept_dict(dept_code);


--
-- Name: exam_record_collection fk_exam_master_dept_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_dept_dict FOREIGN KEY (performed_by) REFERENCES public.dept_dict(dept_code);


--
-- Name: exam_master fk_exam_master_diagsync_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_diagsync_status_dict FOREIGN KEY (diagsync_status) REFERENCES public.diagsync_status_dict(diagsync_code);


--
-- Name: exam_record_collection fk_exam_master_diagsync_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_diagsync_status_dict FOREIGN KEY (diagsync_status) REFERENCES public.diagsync_status_dict(diagsync_code);


--
-- Name: exam_master fk_exam_master_ecg_devices_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_ecg_devices_dict FOREIGN KEY (device_id) REFERENCES public.ecg_devices_dict(device_id);


--
-- Name: exam_record_collection fk_exam_master_ecg_devices_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_ecg_devices_dict FOREIGN KEY (device_id) REFERENCES public.ecg_devices_dict(device_id);


--
-- Name: exam_master fk_exam_master_exam_class_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_exam_class_dict FOREIGN KEY (exam_class) REFERENCES public.exam_class_dict(exam_class_code);


--
-- Name: exam_record_collection fk_exam_master_exam_class_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_exam_class_dict FOREIGN KEY (exam_class) REFERENCES public.exam_class_dict(exam_class_code);


--
-- Name: exam_master fk_exam_master_exam_item_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_exam_item_dict FOREIGN KEY (exam_item) REFERENCES public.exam_item_dict(exam_item_code);


--
-- Name: exam_record_collection fk_exam_master_exam_item_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_exam_item_dict FOREIGN KEY (exam_item) REFERENCES public.exam_item_dict(exam_item_code);


--
-- Name: exam_master fk_exam_master_exam_priority_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_exam_priority_dict FOREIGN KEY (priority) REFERENCES public.exam_priority_dict(priority_code);


--
-- Name: exam_record_collection fk_exam_master_exam_priority_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_exam_priority_dict FOREIGN KEY (priority) REFERENCES public.exam_priority_dict(priority_code);


--
-- Name: exam_master fk_exam_master_exam_result_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_exam_result_status_dict FOREIGN KEY (result_status) REFERENCES public.exam_result_status_dict(exam_result_status_code);


--
-- Name: exam_record_collection fk_exam_master_exam_result_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_exam_result_status_dict FOREIGN KEY (result_status) REFERENCES public.exam_result_status_dict(exam_result_status_code);


--
-- Name: exam_master fk_exam_master_export_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_export_status_dict FOREIGN KEY (export_status) REFERENCES public.export_status_dict(export_code);


--
-- Name: exam_record_collection fk_exam_master_export_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_export_status_dict FOREIGN KEY (export_status) REFERENCES public.export_status_dict(export_code);


--
-- Name: exam_master fk_exam_master_filechange_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_filechange_status_dict FOREIGN KEY (filechange_status) REFERENCES public.change_status_dict(change_code);


--
-- Name: exam_master fk_exam_master_filedelivery_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_filedelivery_status_dict FOREIGN KEY (filedelivery_status) REFERENCES public.filedelivery_status_dict(filedelivery_code);


--
-- Name: exam_record_collection fk_exam_master_filedelivery_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_filedelivery_status_dict FOREIGN KEY (filedelivery_status) REFERENCES public.filedelivery_status_dict(filedelivery_code);


--
-- Name: exam_master_item_data fk_exam_master_item_data_media_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master_item_data
    ADD CONSTRAINT fk_exam_master_item_data_media_dict FOREIGN KEY (media) REFERENCES public.media_dict(id);


--
-- Name: exam_master fk_exam_master_match_style_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_match_style_dict FOREIGN KEY (match_style) REFERENCES public.match_style_dict(match_style_code);


--
-- Name: exam_master fk_exam_master_pacemaker_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_pacemaker_dict FOREIGN KEY (pacemake) REFERENCES public.pacemaker_dict(pacemaker_code);


--
-- Name: exam_record_collection fk_exam_master_pacemaker_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_pacemaker_dict FOREIGN KEY (pacemake) REFERENCES public.pacemaker_dict(pacemaker_code);


--
-- Name: exam_master fk_exam_master_patient_source_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_patient_source_dict FOREIGN KEY (patient_source) REFERENCES public.patient_source_dict(patient_source_code);


--
-- Name: exam_record_collection fk_exam_master_patient_source_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_patient_source_dict FOREIGN KEY (patient_source) REFERENCES public.patient_source_dict(patient_source_code);


--
-- Name: exam_master fk_exam_master_pressure_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_pressure_unit_dict FOREIGN KEY (pressure_unit) REFERENCES public.pressure_unit_dict(unit_code);


--
-- Name: exam_record_collection fk_exam_master_pressure_unit_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_pressure_unit_dict FOREIGN KEY (pressure_unit) REFERENCES public.pressure_unit_dict(unit_code);


--
-- Name: exam_master fk_exam_master_print_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_print_status_dict FOREIGN KEY (print_status) REFERENCES public.print_status_dict(print_code);


--
-- Name: exam_record_collection fk_exam_master_print_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_print_status_dict FOREIGN KEY (print_status) REFERENCES public.print_status_dict(print_code);


--
-- Name: exam_master fk_exam_master_req_dept_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_req_dept_dict FOREIGN KEY (req_dept) REFERENCES public.req_dept_dict(dept_code);


--
-- Name: exam_master fk_exam_master_severity_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_severity_dict FOREIGN KEY (severity) REFERENCES public.severity_dict(severity_code);


--
-- Name: exam_record_collection fk_exam_master_severity_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_severity_dict FOREIGN KEY (severity) REFERENCES public.severity_dict(severity_code);


--
-- Name: exam_master fk_exam_master_upload_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_upload_status_dict FOREIGN KEY (upload_status) REFERENCES public.upload_status_dict(upload_code);


--
-- Name: exam_record_collection fk_exam_master_upload_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_upload_status_dict FOREIGN KEY (upload_status) REFERENCES public.upload_status_dict(upload_code);


--
-- Name: exam_master fk_exam_master_users_regist; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_users_regist FOREIGN KEY (regist_user_id) REFERENCES public.users(user_id);


--
-- Name: exam_record_collection fk_exam_master_users_regist; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_users_regist FOREIGN KEY (regist_user_id) REFERENCES public.users(user_id);


--
-- Name: exam_master fk_exam_master_users_reporter; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_users_reporter FOREIGN KEY (reporter) REFERENCES public.users(user_id);


--
-- Name: exam_record_collection fk_exam_master_users_reporter; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_users_reporter FOREIGN KEY (reporter) REFERENCES public.users(user_id);


--
-- Name: exam_master fk_exam_master_users_req_consultation; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_users_req_consultation FOREIGN KEY (req_consultation_physician) REFERENCES public.users(user_id);


--
-- Name: exam_record_collection fk_exam_master_users_req_consultation; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_users_req_consultation FOREIGN KEY (req_consultation_physician) REFERENCES public.users(user_id);


--
-- Name: exam_master fk_exam_master_users_technician; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_master
    ADD CONSTRAINT fk_exam_master_users_technician FOREIGN KEY (technician) REFERENCES public.users(user_id);


--
-- Name: exam_record_collection fk_exam_master_users_technician; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_record_collection
    ADD CONSTRAINT fk_exam_master_users_technician FOREIGN KEY (technician) REFERENCES public.users(user_id);


--
-- Name: exam_measure_history fk_exam_measure_history_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_measure_history
    ADD CONSTRAINT fk_exam_measure_history_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: exam_measure_history fk_exam_measure_history_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_measure_history
    ADD CONSTRAINT fk_exam_measure_history_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: exam_patient_history fk_exam_patient_history_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_patient_history
    ADD CONSTRAINT fk_exam_patient_history_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: exam_patient_history fk_exam_patient_history_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_patient_history
    ADD CONSTRAINT fk_exam_patient_history_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: exam_print_history fk_exam_print_history_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_print_history
    ADD CONSTRAINT fk_exam_print_history_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: exam_print_history fk_exam_print_history_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_print_history
    ADD CONSTRAINT fk_exam_print_history_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: exam_reading_history fk_exam_reading_history_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_reading_history
    ADD CONSTRAINT fk_exam_reading_history_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: exam_reading_history fk_exam_reading_history_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_reading_history
    ADD CONSTRAINT fk_exam_reading_history_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: exam_reason_history fk_exam_reason_history_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_reason_history
    ADD CONSTRAINT fk_exam_reason_history_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: exam_reason_history fk_exam_reason_history_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_reason_history
    ADD CONSTRAINT fk_exam_reason_history_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: exam_savereport_history fk_exam_savereport_history_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_savereport_history
    ADD CONSTRAINT fk_exam_savereport_history_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: exam_savereport_history fk_exam_savereport_history_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_savereport_history
    ADD CONSTRAINT fk_exam_savereport_history_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: exam_upload_history fk_exam_upload_history_exam_master; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_upload_history
    ADD CONSTRAINT fk_exam_upload_history_exam_master FOREIGN KEY (exam_id) REFERENCES public.exam_master(exam_id);


--
-- Name: exam_upload_history fk_exam_upload_history_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.exam_upload_history
    ADD CONSTRAINT fk_exam_upload_history_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: in_diagnosing fk_in_diagnosing_exam_result_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.in_diagnosing
    ADD CONSTRAINT fk_in_diagnosing_exam_result_status_dict FOREIGN KEY (bak_status) REFERENCES public.exam_result_status_dict(exam_result_status_code);


--
-- Name: in_diagnosing fk_in_diagnosing_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.in_diagnosing
    ADD CONSTRAINT fk_in_diagnosing_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: message_group_of_user fk_message_group_of_user_message_group; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_group_of_user
    ADD CONSTRAINT fk_message_group_of_user_message_group FOREIGN KEY (group_id) REFERENCES public.message_group(group_id);


--
-- Name: message_group_of_user fk_message_group_of_user_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_group_of_user
    ADD CONSTRAINT fk_message_group_of_user_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: message_group fk_message_group_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_group
    ADD CONSTRAINT fk_message_group_users FOREIGN KEY (create_by) REFERENCES public.users(user_id);


--
-- Name: message_records fk_message_records_message_group; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_records
    ADD CONSTRAINT fk_message_records_message_group FOREIGN KEY (group_id) REFERENCES public.message_group(group_id);


--
-- Name: message_records fk_message_records_message_type_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_records
    ADD CONSTRAINT fk_message_records_message_type_dict FOREIGN KEY (message_type) REFERENCES public.message_type_dict(message_type_code);


--
-- Name: message_records fk_message_records_users_dest; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_records
    ADD CONSTRAINT fk_message_records_users_dest FOREIGN KEY (dest_user_id) REFERENCES public.users(user_id);


--
-- Name: message_records fk_message_records_users_src; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.message_records
    ADD CONSTRAINT fk_message_records_users_src FOREIGN KEY (src_user_id) REFERENCES public.users(user_id);


--
-- Name: patient_info fk_patient_info_item_status_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.patient_info
    ADD CONSTRAINT fk_patient_info_item_status_dict FOREIGN KEY (item_status) REFERENCES public.item_status_dict(status_code);


--
-- Name: patient_info fk_patient_info_race_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.patient_info
    ADD CONSTRAINT fk_patient_info_race_dict FOREIGN KEY (race) REFERENCES public.race_dict(race_flag);


--
-- Name: patient_info fk_patient_info_sex_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.patient_info
    ADD CONSTRAINT fk_patient_info_sex_dict FOREIGN KEY (sex) REFERENCES public.sex_dict(sex_flag);


--
-- Name: right_detail fk_right_detail_right_class; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.right_detail
    ADD CONSTRAINT fk_right_detail_right_class FOREIGN KEY (class_id) REFERENCES public.right_class(class_id);


--
-- Name: right_of_role fk_right_of_role_dept_dict; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.right_of_role
    ADD CONSTRAINT fk_right_of_role_dept_dict FOREIGN KEY (dept_code) REFERENCES public.dept_dict(dept_code);


--
-- Name: right_of_role fk_right_of_role_right_detail; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.right_of_role
    ADD CONSTRAINT fk_right_of_role_right_detail FOREIGN KEY (right_id) REFERENCES public.right_detail(right_id);


--
-- Name: right_of_role fk_right_of_role_role_class; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.right_of_role
    ADD CONSTRAINT fk_right_of_role_role_class FOREIGN KEY (role_class_id) REFERENCES public.role_class(class_id);


--
-- Name: role_of_user fk_role_of_user_role_class; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.role_of_user
    ADD CONSTRAINT fk_role_of_user_role_class FOREIGN KEY (class_id) REFERENCES public.role_class(class_id);


--
-- Name: role_of_user fk_role_of_user_users; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.role_of_user
    ADD CONSTRAINT fk_role_of_user_users FOREIGN KEY (user_id) REFERENCES public.users(user_id);


--
-- Name: SCHEMA public; Type: ACL; Schema: -; Owner: postgres
--

REVOKE USAGE ON SCHEMA public FROM PUBLIC;
GRANT ALL ON SCHEMA public TO PUBLIC;


--
-- PostgreSQL database dump complete
--

\unrestrict NtADPhDQLRccx9z9qUqMlef6T8WHIqGYNHJxv8AG6kG2fufyeOGEaXALwd1SoFL

