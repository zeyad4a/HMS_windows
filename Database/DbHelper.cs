using MySqlConnector;

namespace HMS_WinForms.Database
{
    public static class DbHelper
    {
        private static string _connStr = "Server=localhost;Database=hms_winforms;User=root;Password=;CharSet=utf8mb4;";

        public static MySqlConnection GetConnection() => new MySqlConnection(_connStr);

        // ========== ADMIN ==========
        public static (bool ok, string name) AdminLogin(string u, string p)
        {
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT username FROM admins WHERE username=@u AND password=@p", c);
            cmd.Parameters.AddWithValue("@u", u); cmd.Parameters.AddWithValue("@p", p);
            var r = cmd.ExecuteScalar();
            return r != null ? (true, r.ToString()!) : (false, "");
        }

        // ========== DOCTOR LOGIN ==========
        public static (bool ok, Models.Doctor? doc) DoctorLogin(string email, string pass)
        {
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT d.*,s.name as sn FROM doctors d LEFT JOIN specializations s ON d.specialization_id=s.id WHERE d.email=@e AND d.password=@p", c);
            cmd.Parameters.AddWithValue("@e", email); cmd.Parameters.AddWithValue("@p", pass);
            using var r = cmd.ExecuteReader();
            if (r.Read()) return (true, MapDoctor(r));
            return (false, null);
        }

        public static List<Models.Doctor> GetAllDoctors()
        {
            var list = new List<Models.Doctor>();
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT d.*,s.name as sn FROM doctors d LEFT JOIN specializations s ON d.specialization_id=s.id ORDER BY d.id DESC", c);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapDoctor(r));
            return list;
        }

        public static List<Models.Doctor> GetDoctorsBySpec(int sid)
        {
            var list = new List<Models.Doctor>();
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT d.*,s.name as sn FROM doctors d LEFT JOIN specializations s ON d.specialization_id=s.id WHERE d.specialization_id=@s ORDER BY d.name", c);
            cmd.Parameters.AddWithValue("@s", sid);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapDoctor(r));
            return list;
        }

        public static bool AddDoctor(string name, string email, string pass, int specId, decimal fees)
        {
            try { using var c = GetConnection(); c.Open();
                using var cmd = new MySqlCommand("INSERT INTO doctors(name,email,password,specialization_id,fees)VALUES(@n,@e,@p,@s,@f)", c);
                cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", pass); cmd.Parameters.AddWithValue("@s", specId);
                cmd.Parameters.AddWithValue("@f", fees); return cmd.ExecuteNonQuery() > 0;
            } catch { return false; }
        }

        public static bool UpdateDoctor(int id, string name, string email, string pass, int specId, decimal fees)
        {
            try { using var c = GetConnection(); c.Open();
                using var cmd = new MySqlCommand("UPDATE doctors SET name=@n,email=@e,password=@p,specialization_id=@s,fees=@f WHERE id=@id", c);
                cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", pass); cmd.Parameters.AddWithValue("@s", specId);
                cmd.Parameters.AddWithValue("@f", fees); cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            } catch { return false; }
        }

        public static bool DeleteDoctor(int id)
        {
            try { using var c = GetConnection(); c.Open();
                using var cmd = new MySqlCommand("DELETE FROM doctors WHERE id=@id", c);
                cmd.Parameters.AddWithValue("@id", id); return cmd.ExecuteNonQuery() > 0;
            } catch { return false; }
        }

        static Models.Doctor MapDoctor(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"), Name = r.GetString("name"), Email = r.GetString("email"),
            Password = r.GetString("password"),
            SpecializationId = r.IsDBNull(r.GetOrdinal("specialization_id")) ? null : r.GetInt32("specialization_id"),
            SpecializationName = r.IsDBNull(r.GetOrdinal("sn")) ? "" : r.GetString("sn"),
            Fees = r.GetDecimal("fees")
        };

        // ========== PATIENTS ==========
        public static (bool ok, Models.Patient? pat) PatientLogin(string email, string pass)
        {
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT * FROM patients WHERE email=@e AND password=@p", c);
            cmd.Parameters.AddWithValue("@e", email); cmd.Parameters.AddWithValue("@p", pass);
            using var r = cmd.ExecuteReader();
            if (r.Read()) return (true, MapPatient(r));
            return (false, null);
        }

        public static bool RegisterPatient(string name, string email, string pass, string phone, string gender, int age)
        {
            try { using var c = GetConnection(); c.Open();
                using var cmd = new MySqlCommand("INSERT INTO patients(full_name,email,password,phone,gender,age)VALUES(@n,@e,@p,@ph,@g,@a)", c);
                cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", pass); cmd.Parameters.AddWithValue("@ph", phone);
                cmd.Parameters.AddWithValue("@g", gender); cmd.Parameters.AddWithValue("@a", age);
                return cmd.ExecuteNonQuery() > 0;
            } catch { return false; }
        }

        public static List<Models.Patient> GetAllPatients()
        {
            var list = new List<Models.Patient>();
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT * FROM patients ORDER BY id DESC", c);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapPatient(r));
            return list;
        }

        public static bool UpdatePatient(int id, string name, string phone, string gender, int age, string pass)
        {
            try { using var c = GetConnection(); c.Open();
                using var cmd = new MySqlCommand("UPDATE patients SET full_name=@n,phone=@ph,gender=@g,age=@a,password=@p WHERE id=@id", c);
                cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@ph", phone);
                cmd.Parameters.AddWithValue("@g", gender); cmd.Parameters.AddWithValue("@a", age);
                cmd.Parameters.AddWithValue("@p", pass); cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            } catch { return false; }
        }

        static Models.Patient MapPatient(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"), FullName = r.GetString("full_name"), Email = r.GetString("email"),
            Password = r.GetString("password"),
            Phone = r.IsDBNull(r.GetOrdinal("phone")) ? "" : r.GetString("phone"),
            Gender = r.IsDBNull(r.GetOrdinal("gender")) ? "" : r.GetString("gender"),
            Age = r.IsDBNull(r.GetOrdinal("age")) ? 0 : r.GetInt32("age")
        };

        // ========== SPECIALIZATIONS ==========
        public static List<Models.Specialization> GetAllSpecializations()
        {
            var list = new List<Models.Specialization>();
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT * FROM specializations ORDER BY name", c);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(new() { Id = r.GetInt32("id"), Name = r.GetString("name") });
            return list;
        }

        public static bool AddSpecialization(string name)
        {
            try { using var c = GetConnection(); c.Open();
                using var cmd = new MySqlCommand("INSERT INTO specializations(name)VALUES(@n)", c);
                cmd.Parameters.AddWithValue("@n", name); return cmd.ExecuteNonQuery() > 0;
            } catch { return false; }
        }

        public static bool UpdateSpecialization(int id, string name)
        {
            try { using var c = GetConnection(); c.Open();
                using var cmd = new MySqlCommand("UPDATE specializations SET name=@n WHERE id=@id", c);
                cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            } catch { return false; }
        }

        public static bool DeleteSpecialization(int id)
        {
            try { using var c = GetConnection(); c.Open();
                using var cmd = new MySqlCommand("DELETE FROM specializations WHERE id=@id", c);
                cmd.Parameters.AddWithValue("@id", id); return cmd.ExecuteNonQuery() > 0;
            } catch { return false; }
        }

        // ========== APPOINTMENTS ==========
        public static List<Models.Appointment> GetAllAppointments()
        {
            var list = new List<Models.Appointment>();
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT a.*,p.full_name as pn,d.name as dn,s.name as sn FROM appointments a JOIN patients p ON a.patient_id=p.id JOIN doctors d ON a.doctor_id=d.id LEFT JOIN specializations s ON d.specialization_id=s.id ORDER BY a.appointment_date DESC,a.appointment_time DESC", c);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapAppt(r));
            return list;
        }

        public static List<Models.Appointment> GetApptByDoctor(int did)
        {
            var list = new List<Models.Appointment>();
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT a.*,p.full_name as pn,d.name as dn,s.name as sn FROM appointments a JOIN patients p ON a.patient_id=p.id JOIN doctors d ON a.doctor_id=d.id LEFT JOIN specializations s ON d.specialization_id=s.id WHERE a.doctor_id=@did ORDER BY a.appointment_date DESC", c);
            cmd.Parameters.AddWithValue("@did", did);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapAppt(r));
            return list;
        }

        public static List<Models.Appointment> GetApptByPatient(int pid)
        {
            var list = new List<Models.Appointment>();
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT a.*,p.full_name as pn,d.name as dn,s.name as sn FROM appointments a JOIN patients p ON a.patient_id=p.id JOIN doctors d ON a.doctor_id=d.id LEFT JOIN specializations s ON d.specialization_id=s.id WHERE a.patient_id=@pid ORDER BY a.appointment_date DESC", c);
            cmd.Parameters.AddWithValue("@pid", pid);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapAppt(r));
            return list;
        }

        public static List<Models.Appointment> GetTodayApptByDoctor(int did)
        {
            var list = new List<Models.Appointment>();
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT a.*,p.full_name as pn,d.name as dn,s.name as sn FROM appointments a JOIN patients p ON a.patient_id=p.id JOIN doctors d ON a.doctor_id=d.id LEFT JOIN specializations s ON d.specialization_id=s.id WHERE a.doctor_id=@did AND a.appointment_date=CURDATE() ORDER BY a.appointment_time", c);
            cmd.Parameters.AddWithValue("@did", did);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapAppt(r));
            return list;
        }

        public static bool BookAppointment(int pid, int did, DateTime date, TimeSpan time)
        {
            try { using var c = GetConnection(); c.Open();
                using var cmd = new MySqlCommand("INSERT INTO appointments(patient_id,doctor_id,appointment_date,appointment_time,status)VALUES(@pid,@did,@d,@t,'معلق')", c);
                cmd.Parameters.AddWithValue("@pid", pid); cmd.Parameters.AddWithValue("@did", did);
                cmd.Parameters.AddWithValue("@d", date.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@t", time.ToString(@"hh\:mm\:ss"));
                return cmd.ExecuteNonQuery() > 0;
            } catch { return false; }
        }

        public static bool UpdateApptStatus(int id, string status)
        {
            try { using var c = GetConnection(); c.Open();
                using var cmd = new MySqlCommand("UPDATE appointments SET status=@s WHERE id=@id", c);
                cmd.Parameters.AddWithValue("@s", status); cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            } catch { return false; }
        }

        static Models.Appointment MapAppt(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"), PatientId = r.GetInt32("patient_id"), PatientName = r.GetString("pn"),
            DoctorId = r.GetInt32("doctor_id"), DoctorName = r.GetString("dn"),
            SpecializationName = r.IsDBNull(r.GetOrdinal("sn")) ? "" : r.GetString("sn"),
            AppointmentDate = r.GetDateTime("appointment_date"), AppointmentTime = r.GetTimeSpan("appointment_time"),
            Status = r.GetString("status"), CreatedAt = r.GetDateTime("created_at")
        };

        // ========== MEDICAL RECORDS ==========
        public static List<Models.MedicalRecord> GetMRByPatient(int pid)
        {
            var list = new List<Models.MedicalRecord>();
            using var c = GetConnection(); c.Open();
            using var cmd = new MySqlCommand("SELECT mr.*,p.full_name as pn,d.name as dn FROM medical_records mr JOIN patients p ON mr.patient_id=p.id JOIN doctors d ON mr.doctor_id=d.id WHERE mr.patient_id=@pid ORDER BY mr.created_at DESC", c);
            cmd.Parameters.AddWithValue("@pid", pid);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapMR(r));
            return list;
        }

        public static bool AddMedicalRecord(int apptId, int pid, int did, string diag, string treat, string notes)
        {
            try { using var c = GetConnection(); c.Open();
                using var cmd = new MySqlCommand("INSERT INTO medical_records(appointment_id,patient_id,doctor_id,diagnosis,treatment,notes)VALUES(@a,@p,@d,@diag,@t,@n)", c);
                cmd.Parameters.AddWithValue("@a", apptId); cmd.Parameters.AddWithValue("@p", pid);
                cmd.Parameters.AddWithValue("@d", did); cmd.Parameters.AddWithValue("@diag", diag);
                cmd.Parameters.AddWithValue("@t", treat); cmd.Parameters.AddWithValue("@n", notes);
                return cmd.ExecuteNonQuery() > 0;
            } catch { return false; }
        }

        static Models.MedicalRecord MapMR(MySqlDataReader r) => new()
        {
            Id = r.GetInt32("id"), AppointmentId = r.GetInt32("appointment_id"),
            PatientId = r.GetInt32("patient_id"), PatientName = r.GetString("pn"),
            DoctorId = r.GetInt32("doctor_id"), DoctorName = r.GetString("dn"),
            Diagnosis = r.IsDBNull(r.GetOrdinal("diagnosis")) ? "" : r.GetString("diagnosis"),
            Treatment = r.IsDBNull(r.GetOrdinal("treatment")) ? "" : r.GetString("treatment"),
            Notes = r.IsDBNull(r.GetOrdinal("notes")) ? "" : r.GetString("notes"),
            CreatedAt = r.GetDateTime("created_at")
        };

        // ========== STATS ==========
        public static int CountDoctors() { using var c = GetConnection(); c.Open(); using var cmd = new MySqlCommand("SELECT COUNT(*) FROM doctors", c); return Convert.ToInt32(cmd.ExecuteScalar()); }
        public static int CountPatients() { using var c = GetConnection(); c.Open(); using var cmd = new MySqlCommand("SELECT COUNT(*) FROM patients", c); return Convert.ToInt32(cmd.ExecuteScalar()); }
        public static int CountAppointments() { using var c = GetConnection(); c.Open(); using var cmd = new MySqlCommand("SELECT COUNT(*) FROM appointments", c); return Convert.ToInt32(cmd.ExecuteScalar()); }
        public static int CountTodayAppt() { using var c = GetConnection(); c.Open(); using var cmd = new MySqlCommand("SELECT COUNT(*) FROM appointments WHERE appointment_date=CURDATE()", c); return Convert.ToInt32(cmd.ExecuteScalar()); }
        public static int CountPendingByDoc(int did) { using var c = GetConnection(); c.Open(); using var cmd = new MySqlCommand("SELECT COUNT(*) FROM appointments WHERE doctor_id=@d AND status='معلق'", c); cmd.Parameters.AddWithValue("@d", did); return Convert.ToInt32(cmd.ExecuteScalar()); }
        public static int CountPatientsByDoc(int did) { using var c = GetConnection(); c.Open(); using var cmd = new MySqlCommand("SELECT COUNT(DISTINCT patient_id) FROM appointments WHERE doctor_id=@d", c); cmd.Parameters.AddWithValue("@d", did); return Convert.ToInt32(cmd.ExecuteScalar()); }
        public static int CountUpcomingByPat(int pid) { using var c = GetConnection(); c.Open(); using var cmd = new MySqlCommand("SELECT COUNT(*) FROM appointments WHERE patient_id=@p AND appointment_date>=CURDATE() AND status!='ملغي'", c); cmd.Parameters.AddWithValue("@p", pid); return Convert.ToInt32(cmd.ExecuteScalar()); }
        public static int CountMRByPat(int pid) { using var c = GetConnection(); c.Open(); using var cmd = new MySqlCommand("SELECT COUNT(*) FROM medical_records WHERE patient_id=@p", c); cmd.Parameters.AddWithValue("@p", pid); return Convert.ToInt32(cmd.ExecuteScalar()); }
    }
}
