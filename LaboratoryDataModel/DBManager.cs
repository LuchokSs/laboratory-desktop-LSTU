using LaboratoryDataModel.Model;
using LaboratoryDesktop.Model;
using Microsoft.VisualBasic;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace LaboratoryDesktop
{
    public static class DBManager
    {
        public static string ConnectionString { get; set; } = "Host=localhost:11337;Database=postgres;Username=postgres;Password=Feanor-2006";

        public static List<Custom> GetCustoms()
        {
            var customs = new List<Custom>();

            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = @"
                SELECT custom_id, custom_date, custom_provider, custom_total::numeric 
                FROM custom 
                ORDER BY custom_date DESC";

            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                customs.Add(new Custom
                {
                    Id = reader.GetInt32(reader.GetOrdinal("custom_id")),
                    PurchaseDate = reader.GetDateTime(reader.GetOrdinal("custom_date")),
                    Supplier = reader.GetString(reader.GetOrdinal("custom_provider")).Trim(),
                    Amount = (float)reader.GetDecimal(reader.GetOrdinal("custom_total"))
                });
            }

            return customs;
        }

        public static int AddCustom(Custom custom)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = @"
                INSERT INTO custom (custom_date, custom_provider, custom_total) 
                VALUES (@date, @provider, @total) 
                RETURNING custom_id";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@date", custom.PurchaseDate);
            command.Parameters.AddWithValue("@provider", custom.Supplier);
            command.Parameters.AddWithValue("@total", (decimal)custom.Amount);

            return (int)command.ExecuteScalar();
        }

        public static void UpdateCustom(Custom custom)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = @"
                UPDATE custom 
                SET custom_date = @date, 
                    custom_provider = @provider, 
                    custom_total = @total 
                WHERE custom_id = @id";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", custom.Id);
            command.Parameters.AddWithValue("@date", custom.PurchaseDate);
            command.Parameters.AddWithValue("@provider", custom.Supplier);
            command.Parameters.AddWithValue("@total", (decimal)custom.Amount);

            command.ExecuteNonQuery();
        }

        public static void UpdateCustoms(List<Custom> customs)
        {
            foreach (var custom in customs)
            {
                UpdateCustom(custom);
            }
        }

        public static bool DeleteCustom(int id)
        {
            try
            {
                using var connection = new NpgsqlConnection(ConnectionString);
                connection.Open();

                const string sql = "DELETE FROM custom WHERE custom_id = @id";

                using var command = new NpgsqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);

                command.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static List<Reagent> GetReagents()
        {
            var reagents = new List<Reagent>();

            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = "SELECT reagent_id, reagent_name FROM reagent ORDER BY reagent_name";

            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                reagents.Add(new Reagent
                {
                    Id = reader.GetInt32(reader.GetOrdinal("reagent_id")),
                    Name = reader.GetString(reader.GetOrdinal("reagent_name")).Trim()
                });
            }

            return reagents;
        }

        public static int AddReagent(Reagent reagent)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = @"
                INSERT INTO reagent (reagent_name) 
                VALUES (@name) 
                RETURNING reagent_id";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@name", reagent.Name);

            return (int)command.ExecuteScalar();
        }

        public static void UpdateReagent(Reagent reagent)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = @"
                UPDATE reagent 
                SET reagent_name = @name 
                WHERE reagent_id = @id";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", reagent.Id);
            command.Parameters.AddWithValue("@name", reagent.Name);

            command.ExecuteNonQuery();
        }

        public static void UpdateReagents(List<Reagent> reagents)
        {
            foreach (var reagent in reagents)
            {
                UpdateReagent(reagent);
            }
        }

        public static bool DeleteReagent(int id)
        {
            try
            {
                using var connection = new NpgsqlConnection(ConnectionString);
                connection.Open();

                const string sql = "DELETE FROM reagent WHERE reagent_id = @id";

                using var command = new NpgsqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);

                command.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static List<ReagentItem> GetReagentItems()
        {
            var items = new List<ReagentItem>();

            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = @"
                SELECT ri.reagent_item_id, 
                       c.custom_id, c.custom_date, c.custom_provider, c.custom_total::numeric,
                       r.reagent_id, r.reagent_name
                FROM reagent_item ri
                JOIN custom c ON ri.custom_id = c.custom_id
                JOIN reagent r ON ri.reagent_id = r.reagent_id
                ORDER BY c.custom_date DESC";

            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                var custom = new Custom
                {
                    Id = reader.GetInt32(reader.GetOrdinal("custom_id")),
                    PurchaseDate = reader.GetDateTime(reader.GetOrdinal("custom_date")),
                    Supplier = reader.GetString(reader.GetOrdinal("custom_provider")).Trim(),
                    Amount = (float)reader.GetDecimal(reader.GetOrdinal("custom_total"))
                };

                var reagent = new Reagent
                {
                    Id = reader.GetInt32(reader.GetOrdinal("reagent_id")),
                    Name = reader.GetString(reader.GetOrdinal("reagent_name")).Trim()
                };

                items.Add(new ReagentItem
                {
                    Id = reader.GetInt32(reader.GetOrdinal("reagent_item_id")),
                    Custom = custom,
                    Reagent = reagent
                });
            }

            return items;
        }

        public static int AddReagentItem(ReagentItem item)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = @"
                INSERT INTO reagent_item (custom_id, reagent_id) 
                VALUES (@customId, @reagentId) 
                RETURNING reagent_item_id";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@customId", item.Custom.Id);
            command.Parameters.AddWithValue("@reagentId", item.Reagent.Id);

            return (int)command.ExecuteScalar();
        }

        public static int AddReagentItem(int customId, int reagentId)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = @"
                INSERT INTO reagent_item (custom_id, reagent_id) 
                VALUES (@customId, @reagentId) 
                RETURNING reagent_item_id";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@customId", customId);
            command.Parameters.AddWithValue("@reagentId", reagentId);

            return (int)command.ExecuteScalar();
        }

        public static void UpdateReagentItem(ReagentItem item)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = @"
                UPDATE reagent_item 
                SET custom_id = @customId, 
                    reagent_id = @reagentId 
                WHERE reagent_item_id = @id";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", item.Id);
            command.Parameters.AddWithValue("@customId", item.Custom.Id);
            command.Parameters.AddWithValue("@reagentId", item.Reagent.Id);

            command.ExecuteNonQuery();
        }

        public static void UpdateReagentItems(List<ReagentItem> items)
        {
            foreach (var item in items)
            {
                UpdateReagentItem(item);
            }
        }

        public static bool DeleteReagentItem(int id)
        {
            try
            {
                using var connection = new NpgsqlConnection(ConnectionString);
                connection.Open();

                const string sql = "DELETE FROM reagent_item WHERE reagent_item_id = @id";

                using var command = new NpgsqlCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);

                command.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static Custom GetCustomById(int id)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = @"
                SELECT custom_id, custom_date, custom_provider, custom_total::numeric 
                FROM custom 
                WHERE custom_id = @id";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Custom
                {
                    Id = reader.GetInt32(reader.GetOrdinal("custom_id")),
                    PurchaseDate = reader.GetDateTime(reader.GetOrdinal("custom_date")),
                    Supplier = reader.GetString(reader.GetOrdinal("custom_provider")).Trim(),
                    Amount = (float)reader.GetDecimal(reader.GetOrdinal("custom_total"))
                };
            }

            return null;
        }

        public static Reagent GetReagentById(int id)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = "SELECT reagent_id, reagent_name FROM reagent WHERE reagent_id = @id";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Reagent
                {
                    Id = reader.GetInt32(reader.GetOrdinal("reagent_id")),
                    Name = reader.GetString(reader.GetOrdinal("reagent_name")).Trim()
                };
            }

            return null;
        }

        public static ReagentItem GetReagentItemById(int id)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = @"
                SELECT ri.reagent_item_id, 
                       c.custom_id, c.custom_date, c.custom_provider, c.custom_total::numeric,
                       r.reagent_id, r.reagent_name
                FROM reagent_item ri
                JOIN custom c ON ri.custom_id = c.custom_id
                JOIN reagent r ON ri.reagent_id = r.reagent_id
                WHERE ri.reagent_item_id = @id";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                var custom = new Custom
                {
                    Id = reader.GetInt32(reader.GetOrdinal("custom_id")),
                    PurchaseDate = reader.GetDateTime(reader.GetOrdinal("custom_date")),
                    Supplier = reader.GetString(reader.GetOrdinal("custom_provider")).Trim(),
                    Amount = (float)reader.GetDecimal(reader.GetOrdinal("custom_total"))
                };

                var reagent = new Reagent
                {
                    Id = reader.GetInt32(reader.GetOrdinal("reagent_id")),
                    Name = reader.GetString(reader.GetOrdinal("reagent_name")).Trim()
                };

                return new ReagentItem
                {
                    Id = reader.GetInt32(reader.GetOrdinal("reagent_item_id")),
                    Custom = custom,
                    Reagent = reagent
                };
            }

            return null;
        }

        public static bool TestConnection()
        {
            try
            {
                using var connection = new NpgsqlConnection(ConnectionString);
                connection.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static Orderer GetOrCreateOrderer(string phone, string name)
        {
            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT client_id, client_number, client_name FROM client WHERE client_number = @phone", conn);
            cmd.Parameters.AddWithValue("@phone", NpgsqlTypes.NpgsqlDbType.Char, 10, phone[0..10]);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Orderer
                {
                    Id = reader.GetInt32(0),
                    Phone = reader.GetString(1).Trim(),
                    Name = reader.GetString(2).Trim()
                };
            }
            reader.Close();

            using var insertCmd = new NpgsqlCommand("INSERT INTO client (client_number, client_name) VALUES (@phone, @name) RETURNING client_id", conn);
            insertCmd.Parameters.AddWithValue("@phone", NpgsqlTypes.NpgsqlDbType.Char, 10, phone[0..10]);
            insertCmd.Parameters.AddWithValue("@name", name);

            var newId = (int)insertCmd.ExecuteScalar();

            return new Orderer
            {
                Id = newId,
                Phone = phone,
                Name = name
            };
        }

        public static List<Biomaterial> GetAllBiomaterials(int? userId)
        {
            var result = new List<Biomaterial>();

            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            NpgsqlCommand cmd;

            if (userId is null)
            {
                cmd = new NpgsqlCommand("SELECT B.biomaterial_id, biomaterial_receipt, biomaterial_returned, biomaterial_status, CB.client_id, biomaterial_processed FROM biomaterial AS B INNER JOIN client_biomaterial AS CB ON B.biomaterial_id = CB.biomaterial_id ORDER BY biomaterial_receipt DESC, biomaterial_id DESC", conn);
            }
            else
            {
                cmd = new NpgsqlCommand("SELECT B.biomaterial_id, biomaterial_receipt, biomaterial_returned, biomaterial_status, CB.client_id, biomaterial_processed FROM biomaterial AS B INNER JOIN client_biomaterial AS CB ON B.biomaterial_id = CB.biomaterial_id WHERE CB.client_id = @userId ORDER BY biomaterial_receipt DESC, biomaterial_id DESC", conn);
                cmd.Parameters.AddWithValue("@userId", userId);
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var biomaterial = new Biomaterial
                {
                    Id = reader.GetInt32(0),
                    OrderDate = reader.GetDateTime(1),
                    ReceievedDate = reader.IsDBNull(2) ? null : reader.GetDateTime(2),
                    Status = reader.GetString(3).Trim(),
                    OrderereId = reader.GetInt32(4),
                    CompleteDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
                };
                result.Add(biomaterial);
            }

            return result;
        }

        public static List<Biomaterial> GetAllActiveBiomaterials()
        {
            var result = new List<Biomaterial>();

            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            NpgsqlCommand cmd;

           cmd = new NpgsqlCommand("SELECT * FROM active_biomaterials", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var biomaterial = new Biomaterial
                {
                    Id = reader.GetInt32(0),
                    OrderDate = reader.GetDateTime(1),
                    Status = reader.GetString(2).Trim(),
                    OrderereId = reader.GetInt32(3),
                };
                result.Add(biomaterial);
            }

            return result;
        }

        public static void ReceieveBiomaterial(int id)
        {
            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "UPDATE biomaterial SET biomaterial_returned = @date, biomaterial_status = @status WHERE biomaterial_id = @id AND biomaterial_status != 'Отменен'",
                conn);
            cmd.Parameters.AddWithValue("@date", DateTime.Now);
            cmd.Parameters.AddWithValue("@status", "Получен");
            cmd.Parameters.AddWithValue("@id", id);

            var rowsAffected = cmd.ExecuteNonQuery();
            if (rowsAffected == 0)
            {
                throw new Exception("Биоматериал не найден или уже отменен");
            }
        }

        public static void CancelBiomaterial(int id)
        {
            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "UPDATE biomaterial SET biomaterial_status = @status WHERE biomaterial_id = @id AND (biomaterial_returned IS NULL)",
                conn);
            cmd.Parameters.AddWithValue("@status", "Отменен");
            cmd.Parameters.AddWithValue("@id", id);

            var rowsAffected = cmd.ExecuteNonQuery();
            if (rowsAffected == 0)
            {
                throw new Exception("Биоматериал не найден или уже получен, отменить невозможно");
            }
        }

        public static List<AnalysisType> GetAnalysisTypes()
        {
            var result = new List<AnalysisType>();

            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT test_type_id, test_name FROM test_type ORDER BY test_type_id", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new AnalysisType
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1).Trim()
                });
            }

            return result;
        }

        public static void CreateBiomaterial(Biomaterial createdBiomaterial, List<RequiredAnalisys> requiredAnalisys)
        {
            if (requiredAnalisys == null || requiredAnalisys.Count == 0)
            {
                throw new ArgumentException("Необходимо указать хотя бы один требуемый анализ");
            }

            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            using var transaction = conn.BeginTransaction();

            try
            {
                using var insertBioCmd = new NpgsqlCommand(
                    "INSERT INTO biomaterial (biomaterial_receipt, biomaterial_status) VALUES (@orderDate, @status) RETURNING biomaterial_id",
                    conn, transaction);
                insertBioCmd.Parameters.AddWithValue("@orderDate", createdBiomaterial.OrderDate);
                insertBioCmd.Parameters.AddWithValue("@status", "Создан");

                var biomaterialId = (int)insertBioCmd.ExecuteScalar();

                using var connectBioCmd = new NpgsqlCommand(
                    "INSERT INTO client_biomaterial (client_id, biomaterial_id) VALUES (@ordererId, @biomaterialId)",
                    conn, transaction);
                connectBioCmd.Parameters.AddWithValue("@ordererId", createdBiomaterial.OrderereId);
                connectBioCmd.Parameters.AddWithValue("@biomaterialId", biomaterialId);
                connectBioCmd.ExecuteNonQuery();

                foreach (var req in requiredAnalisys)
                {
                    using var insertReqCmd = new NpgsqlCommand(
                        "INSERT INTO required_test (biomaterial_id, test_type_id, required_test_result) VALUES (@biomaterialId, @analysistypeId, @result)",
                        conn, transaction);
                    insertReqCmd.Parameters.AddWithValue("@biomaterialId", biomaterialId);
                    insertReqCmd.Parameters.AddWithValue("@analysistypeId", req.AnalysistypeId);
                    insertReqCmd.Parameters.AddWithValue("@result", "Принят в обработку");

                    insertReqCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                createdBiomaterial.Id = biomaterialId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static List<Unit> GetUnits(int accessLevel)
        {
            var units = new List<Unit>();

            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = "SELECT unit_id, unit_access_level, unit_name FROM unit WHERE unit_access_level <= @accessLevel ORDER BY unit_name";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("accessLevel", accessLevel);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                units.Add(new Unit
                {
                    Id = reader.GetInt32(reader.GetOrdinal("unit_id")),
                    RequiredAccessLevel = reader.GetInt32(reader.GetOrdinal("unit_access_level")),
                    Name = reader.GetString(reader.GetOrdinal("unit_name")).Trim()
                });
            }

            return units;
        }

        public static List<Access> GetAccesses(Worker worker, AccessTargetType type, int id)
        {
            List<Access> result = [];
            
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            string sql = """
               SELECT A.access_begin, A.access_end, A.access_id
               FROM ACCESS A INNER JOIN ACCESS_TARGET AS AT ON A.access_id = AT.access_id
               WHERE A.worker_id = @workerId AND AT.access_target_type = @targetType AND (AT.biomaterial_id = @targetId OR AT.unit_id = @targetId OR AT.reagent_id = @targetId)
               ORDER BY A.access_begin DESC
               """;
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("workerId", worker.WorkerId);
            command.Parameters.AddWithValue("targetType", (int)type);
            command.Parameters.AddWithValue("targetId", id);
            var reader = command.ExecuteReader();
            Access temp;

            while (reader.Read())
            {
                result.Add(temp = new Access()
                {
                    Worker = worker,
                    AccessBegin = reader.GetDateTime(0),
                    Duration = null,
                    AccessTargets = [],
                    Id = reader.GetInt32(2)
                });

                if (!reader.IsDBNull(1))
                {
                    temp.Duration = reader.GetDateTime(1) - temp.AccessBegin;
                }
            }

            reader.Close();

            sql =
                """
                SELECT AT.unit_id, AT.reagent_id, AT.biomaterial_id, access_target_type, U.unit_name, R.reagent_name
                FROM access_target AS AT 
                FULL OUTER JOIN unit AS U ON U.unit_id = AT.unit_id
                FULL OUTER JOIN reagent AS R ON AT.reagent_id = R.reagent_id
                WHERE access_id = @accessId
                """;
            command.CommandText = sql;
            foreach (var a in result)
            {
                command.Parameters.Clear();
                command.Parameters.AddWithValue("accessId", a.Id);

                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    AccessTargetType accessTargetType = (AccessTargetType)reader.GetInt32(3);

                    a.AccessTargets.Add(new AccessTarget()
                    {
                        TargetType = accessTargetType,
                        TargetId = accessTargetType switch
                        {
                            AccessTargetType.Biomaterial => reader.GetInt32(2),
                            AccessTargetType.Unit => reader.GetInt32(0),
                            AccessTargetType.ReagentItem => reader.GetInt32(1),
                            _ => -1
                        },
                        Name = accessTargetType switch
                        {
                            AccessTargetType.Biomaterial => "Биоматериал " + reader.GetInt32(2).ToString(),
                            AccessTargetType.Unit => reader.GetString(4).Trim(),
                            AccessTargetType.ReagentItem => reader.GetString(5).Trim(),
                            _ => ""
                        }
                    });
                }

                reader.Close();
            }

            return result;
        }

        public static Worker GetWorker(string name)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = "SELECT worker_access_level, worker_id, worker_fullname FROM worker WHERE worker_fullname = @name";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("name", name);
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Worker()
                {
                    AccessLevel = reader.GetInt32(0),
                    WorkerId = reader.GetInt32(1),
                    WorkerName = reader.GetString(2).Trim()
                };
            }

            return null;
        }

        public static void MarkAccess(Access result)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string sql = @"INSERT INTO ACCESS (access_begin, worker_id) VALUES (@accessBegin, @workerId) RETURNING access_id;";

                var command = new NpgsqlCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("accessBegin", result.AccessBegin);
                command.Parameters.AddWithValue("workerId", result.Worker.WorkerId);

                int id = (int)command.ExecuteScalar()!;

                command.Dispose();

                if (result.AccessTargets.Count == 0) return;

                sql = "";
                command = new NpgsqlCommand();
                command.Parameters.AddWithValue("accessId", id);
                foreach (var at in result.AccessTargets)
                {
                    switch (at.TargetType)
                    {
                        case AccessTargetType.Biomaterial:
                            sql += @"INSERT INTO ACCESS_TARGET (access_id, biomaterial_id, access_target_type) VALUES (@accessId, @biomaterialId, 3);";
                            command.Parameters.AddWithValue("biomaterialId", at.TargetId);
                            break;
                        case AccessTargetType.Unit:
                            sql += "INSERT INTO ACCESS_TARGET (access_id, unit_id, access_target_type) VALUES (@accessId, @unitId, 1);";
                            command.Parameters.AddWithValue("unitId", at.TargetId);
                            break;
                        case AccessTargetType.ReagentItem:
                            sql += @"INSERT INTO ACCESS_TARGET (access_id, reagent_id, access_target_type) VALUES (@accessId, @reagentId, 2);
DELETE FROM REAGENT_ITEM WHERE reagent_item_id = (SELECT reagent_item_id FROM REAGENT_ITEM WHERE reagent_id = @reagentId LIMIT 1);";
                            command.Parameters.AddWithValue("reagentId", at.TargetId);
                            break;
                    }
                }
                command.CommandText = sql;
                command.Connection = connection;
                command.Transaction = transaction;
                command.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (Exception)
            {
                transaction.Rollback();
            }
        }

        public static void CompleteAccess(Access access)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = "UPDATE ACCESS SET access_end = @accessEnd WHERE access_id = @accessId";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("accessEnd", DateTime.Now);
            command.Parameters.AddWithValue("accessId", access.Id);

            command.ExecuteNonQuery();
        }

        public static List<Reagent> GetAvailableReagents()
        {
            var reagents = new List<Reagent>();

            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            const string sql = "SELECT reagent_id, reagent_name FROM reagent AS R WHERE EXISTS (SELECT reagent_id FROM reagent_item AS RI WHERE R.reagent_id = RI.reagent_id) ORDER BY reagent_name";

            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                reagents.Add(new Reagent
                {
                    Id = reader.GetInt32(reader.GetOrdinal("reagent_id")),
                    Name = reader.GetString(reader.GetOrdinal("reagent_name")).Trim()
                });
            }

            return reagents;
        }

        public static Biomaterial GetBiomaterialById(int targetId)
        {
            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            NpgsqlCommand cmd;

            cmd = new NpgsqlCommand("SELECT B.biomaterial_id, biomaterial_receipt, biomaterial_returned, biomaterial_status, CB.client_id, biomaterial_processed FROM biomaterial AS B INNER JOIN client_biomaterial AS CB ON B.biomaterial_id = CB.biomaterial_id WHERE B.biomaterial_id = @biomaterialId ORDER BY biomaterial_receipt DESC", conn);
            cmd.Parameters.AddWithValue("@biomaterialId", targetId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Biomaterial
                {
                    Id = reader.GetInt32(0),
                    OrderDate = reader.GetDateTime(1),
                    ReceievedDate = reader.IsDBNull(2) ? null : reader.GetDateTime(2),
                    Status = reader.GetString(3).Trim(),
                    OrderereId = reader.GetInt32(4),
                    CompleteDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
                };
            }

            return null;
        }

        public static void UpdateBiomaterialStatus(int id, string result, bool isComplete)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            string sql = "UPDATE BIOMATERIAL SET biomaterial_status = @biomaterialStatus";
            if (isComplete)
            {
                sql += ", biomaterial_processed = @date";
            }
            sql += " WHERE biomaterial_id = @biomaterialId";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("biomaterialStatus", result);
            command.Parameters.AddWithValue("biomaterialId", id);
            command.Parameters.AddWithValue("date", DateTime.Now);

            command.ExecuteNonQuery();
        }

        public static List<RequiredAnalisys> GetRequredAnalysis(int id)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();

            List<RequiredAnalisys> result = [];

            const string sql = "SELECT required_test_id, test_type_id, biomaterial_id, required_test_result FROM required_test WHERE biomaterial_id = @id";
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                result.Add(new RequiredAnalisys()
                {
                    AnalysisResult = reader.IsDBNull(3) ? null : reader.GetString(3).Trim(),
                    AnalysistypeId = reader.GetInt32(1),
                    BiomaterialId = reader.GetInt32(2),
                    RequiredAnalysisId = reader.GetInt32(0)
                });
            }

            return result;
        }

        public static void UpdateRequiredAnalysis(List<RequiredAnalisys> requiredAnalisys)
        {
            using var connection = new NpgsqlConnection(ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                string sql = "";

                foreach (var ra in requiredAnalisys)
                {
                    sql = "UPDATE required_test SET required_test_result = @result WHERE required_test_id = @id";
                    using var command = new NpgsqlCommand(sql, connection, transaction);
                    command.Parameters.AddWithValue("result", ra.AnalysisResult);
                    command.Parameters.AddWithValue("id", ra.RequiredAnalysisId);

                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch (Exception)
            {
                transaction.Rollback();
            }
        }
    }
}
