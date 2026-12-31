
using _4EPlatform.Domain.Models.LookUp;
using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using _4EPlatform.Infrastructure.SeedData.SettingFilterColumnSeed;
using _4EPlatform.Infrastructure.SeedData.SettingFilterSeed;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Infrastrucure.Context
{
    public class ContextSeed
    {
        private static AppDBContext _dbContext;
        private static IServiceProvider _serviceProvider;
        private static IConfiguration _configuration;
        public static void Seed(AppDBContext appDbContext, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _dbContext = appDbContext;
            _dbContext.Database.EnsureCreated();
            _serviceProvider = serviceProvider;
            _configuration = configuration;
            //DeleteSettingFiltersByOrgTypes((OrgType)26);
            // DeleteSettingFiltersByOrgTypesAndContexted((OrgType)22, (SettingFilterContext)16);
            var jsonSetting = SeedEntityLK<SettingFilter>("SettingFilters.json", _dbContext.SettingFilters);
            var jsonSettingColoums = SeedEntityLK<SettingFilterColumn>("SettingFilterColumns.json", _dbContext.SettingFilterColumns);

            var settingFilters = SettingFilterSeedData.GetSettingFilters();
            var settingColumns = SettingColumnsSeedData.GetSettingFilterColumns();
            settingFilters.AddRange(jsonSetting);
            settingColumns.AddRange(jsonSettingColoums);
            SeedEntityFromClass(settingFilters, _dbContext.SettingFilters);
            SeedEntityFromClass(settingColumns, _dbContext.SettingFilterColumns);
            LKIdentityType_SeedData();

            SeedRegularPeriod();
            SeedLK_Project();
            SeedLK_SecretLevel();
            LKStudyFilterColumn();
            LKTransactionLevel();
            SeedLKTeamMemberType();
            LkAttachmentType_SeedData();
            LKStudyDirection_SeedData();
        }
        private static void LKIdentityType_SeedData()
        {
            try
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var path = Path.Combine(basePath, "SeedData", "LKIdentityType_SeedData.json");

                if (!File.Exists(path))
                    throw new Exception($"Seed file not found: {path}");

                var json = File.ReadAllText(path);
                var entities = JsonConvert.DeserializeObject<List<LKIdentityType>>(json);

                if (entities == null || !entities.Any())
                    return;

                _dbContext.Database.OpenConnection();
                try
                {
                    var existingDict = _dbContext.LKIdentityTypes
                        .IgnoreQueryFilters()
                        .ToDictionary(x => x.Id, x => x);

                    foreach (var entity in entities)
                    {
                        if (existingDict.TryGetValue(entity.Id, out var existing))
                        {
                            existing.NameAr = entity.NameAr;
                            existing.NameEn = entity.NameEn;
                            existing.IsSeed = entity.IsSeed;
                        }
                        else
                        {
                            entity.CreatedOn = DateTime.Now;
                            _dbContext.LKIdentityTypes.Add(entity);
                        }
                    }

                    _dbContext.SaveChanges();
                }
                finally
                {
                    _dbContext.Database.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Error: {ex.Message}");
                throw;
            }
        }
        private static void SeedLK_SecretLevel()
        {
            try
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var path = Path.Combine(basePath, "SeedData", "LKSecretData_SeedData.json");

                if (!File.Exists(path))
                    throw new Exception($"Seed file not found: {path}");

                var json = File.ReadAllText(path);
                var entities = JsonConvert.DeserializeObject<List<LKSecretLevel>>(json);

                if (entities == null || !entities.Any())
                    return;

                _dbContext.Database.OpenConnection();
                try
                {
                    var existingEntities = _dbContext.LKSecretLevel
                        .IgnoreQueryFilters()
                        .ToDictionary(x => x.Id, x => x);
                    foreach (var entity in entities)
                    {
                        entity.Color = entity.Color ?? "";

                        if (existingEntities.TryGetValue(entity.Id, out var existing))
                        {
                            existing.NameAr = entity.NameAr;
                            existing.NameEn = entity.NameEn;
                            existing.Weight = entity.Weight;
                            existing.Color = entity.Color;
                            existing.IsSeed = entity.IsSeed;
                        }
                        else
                        {
                            entity.CreatedOn = DateTime.Now;
                            _dbContext.LKSecretLevel.Add(entity);
                        }
                    }

                    _dbContext.SaveChanges();
                }
                finally
                {
                    _dbContext.Database.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Error: {ex.Message}");
                throw;
            }
        }
        private static void SeedLK_Project()
        {
            try
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var path = Path.Combine(basePath, "SeedData", "LKProject_SeedData.json");

                if (!File.Exists(path))
                    throw new Exception($"Seed file not found: {path}");

                var json = File.ReadAllText(path);
                var entities = JsonConvert.DeserializeObject<List<LKProject>>(json);

                if (entities == null || !entities.Any())
                    return;

                _dbContext.Database.OpenConnection();
                try
                {
                    var existingDict = _dbContext.LKProject
                        .IgnoreQueryFilters()
                        .ToDictionary(x => x.Id, x => x);

                    foreach (var entity in entities)
                    {
                        if (existingDict.TryGetValue(entity.Id, out var existing))
                        {
                            existing.TitleAr = entity.TitleAr;
                            existing.TitleEn = entity.TitleEn;
                            existing.DesciptionAr = entity.DesciptionAr;
                            existing.DesciptionEn = entity.DesciptionEn;
                            existing.IsSeed = entity.IsSeed;
                        }
                        else
                        {
                            entity.CreatedOn = DateTime.Now;
                            _dbContext.LKProject.Add(entity);
                        }
                    }

                    _dbContext.SaveChanges();
                }
                finally
                {
                    _dbContext.Database.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Error: {ex.Message}");
                throw;
            }
        }
        private static void SeedLKTeamMemberType()
        {
            try
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var path = Path.Combine(basePath, "SeedData", "LKTeamMemberType_SeedData.json");

                if (!File.Exists(path))
                    throw new Exception($"Seed file not found: {path}");

                var json = File.ReadAllText(path);
                var entities = JsonConvert.DeserializeObject<List<LKTeamMemberType>>(json);

                if (entities == null || !entities.Any())
                    return;

                _dbContext.Database.OpenConnection();
                try
                {
                    var existingDict = _dbContext.StudyTeamMemberType
                        .IgnoreQueryFilters()
                        .ToDictionary(x => x.Id, x => x);

                    foreach (var entity in entities)
                    {
                        if (existingDict.TryGetValue(entity.Id, out var existing))
                        {
                            existing.NameAr = entity.NameAr;
                            existing.NameEn = entity.NameEn;
                            existing.IsSeed = entity.IsSeed;
                        }
                        else
                        {
                            entity.CreatedOn = DateTime.Now;
                            _dbContext.StudyTeamMemberType.Add(entity);
                        }
                    }

                    _dbContext.SaveChanges();
                }
                finally
                {
                    _dbContext.Database.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Error: {ex.Message}");
                throw;
            }
        }
        private static void LkAttachmentType_SeedData()
        {
            try
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var path = Path.Combine(basePath, "SeedData", "LkAttachmentType_SeedData.json");

                if (!File.Exists(path))
                    throw new Exception($"Seed file not found: {path}");

                var json = File.ReadAllText(path);
                var entities = JsonConvert.DeserializeObject<List<LkAttachmentType>>(json);

                if (entities == null || !entities.Any())
                    return;

                _dbContext.Database.OpenConnection();
                try
                {
                    var existingDict = _dbContext.LkAttachmentTypes
                        .IgnoreQueryFilters()
                        .ToDictionary(x => x.Id, x => x);

                    foreach (var entity in entities)
                    {
                        if (existingDict.TryGetValue(entity.Id, out var existing))
                        {
                            existing.NameAr = entity.NameAr;
                            existing.NameEn = entity.NameEn;
                            existing.IsSeed = entity.IsSeed;
                        }
                        else
                        {
                            entity.CreatedOn = DateTime.Now;
                            _dbContext.LkAttachmentTypes.Add(entity);
                        }
                    }

                    _dbContext.SaveChanges();
                }
                finally
                {
                    _dbContext.Database.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Error: {ex.Message}");
                throw;
            }
        }
        private static void LKTransactionLevel()
        {
            try
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var path = Path.Combine(basePath, "SeedData", "LKTransactionLevel_SeedData.json");

                if (!File.Exists(path))
                    throw new Exception($"Seed file not found: {path}");

                var json = File.ReadAllText(path);
                var entities = JsonConvert.DeserializeObject<List<LKTransactionLevel>>(json);

                if (entities == null || !entities.Any())
                    return;

                _dbContext.Database.OpenConnection();
                try
                {
                    var existingDict = _dbContext.LKTransactionLevels
                        .IgnoreQueryFilters()
                        .ToDictionary(x => x.Id, x => x);

                    foreach (var entity in entities)
                    {
                        if (existingDict.TryGetValue(entity.Id, out var existing))
                        {
                            existing.NameAr = entity.NameAr;
                            existing.NameEn = entity.NameEn;
                            existing.IsSeed = entity.IsSeed;
                            existing.NumberOfHours = entity.NumberOfHours;
                        }
                        else
                        {
                            entity.CreatedOn = DateTime.Now;
                            _dbContext.LKTransactionLevels.Add(entity);
                        }
                    }

                    _dbContext.SaveChanges();
                }
                finally
                {
                    _dbContext.Database.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Error: {ex.Message}");
                throw;
            }
        }
        private static void LKStudyFilterColumn()
        {
            try
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var path = Path.Combine(basePath, "SeedData", "LKStudyFilterColumnSeedData.json");

                if (!File.Exists(path))
                    throw new Exception($"Seed file not found: {path}");

                var json = File.ReadAllText(path);
                var entities = JsonConvert.DeserializeObject<List<LKStudyFilterColumn>>(json);

                if (entities == null || !entities.Any())
                    return;

                _dbContext.Database.OpenConnection();
                try
                {
                    var existingDict = _dbContext.LKStudyFilterColumns
                        .IgnoreQueryFilters()
                        .ToDictionary(x => x.Id, x => x);

                    foreach (var entity in entities)
                    {
                        if (existingDict.TryGetValue(entity.Id, out var existing))
                        {
                            existing.NameAr = entity.NameAr;
                            existing.NameEn = entity.NameEn;
                            existing.IsSeed = entity.IsSeed;
                        }
                        else
                        {
                            entity.CreatedOn = DateTime.Now;
                            _dbContext.LKStudyFilterColumns.Add(entity);
                        }
                    }

                    _dbContext.SaveChanges();
                }
                finally
                {
                    _dbContext.Database.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Error: {ex.Message}");
                throw;
            }
        }
        private static void SeedLKUpdateDocumentRequest()
        {
            try
            {

                string LkUpdateDocumentRequestJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "LKUpdateDocumentRequest_SeedData.json");

                var LkUpdateDocumentRequests = JsonConvert.DeserializeObject<List<LkUpdateDocumentRequest>>(LkUpdateDocumentRequestJson);

                if (LkUpdateDocumentRequests != null && LkUpdateDocumentRequests.Any())
                    if (LkUpdateDocumentRequests != null && LkUpdateDocumentRequests.Any())
                    {
                        _dbContext.Database.OpenConnection();
                        try
                        {
                            if (!_dbContext.LkUpdateDocumentRequests.Any())
                            {
                                foreach (var LK_IdentityType in LkUpdateDocumentRequests)
                                {
                                    LK_IdentityType.CreatedOn = DateTime.Now;
                                }

                                _dbContext.LkUpdateDocumentRequests.AddRange(LkUpdateDocumentRequests);
                                _dbContext.SaveChanges();
                            }
                            else
                            {
                                var existingLkUpdateDocumentRequestJson = _dbContext.LKTransactionLevels.ToList();
                                var newLkUpdateDocumentRequestJson = LkUpdateDocumentRequests
                                    .Where(na => !existingLkUpdateDocumentRequestJson.Any(ea => ea.NameEn == na.NameEn))
                                    .ToList();

                                if (newLkUpdateDocumentRequestJson.Any())
                                {
                                    foreach (var Agreement in newLkUpdateDocumentRequestJson)
                                    {
                                        Agreement.CreatedOn = DateTime.Now;
                                    }

                                    _dbContext.LkUpdateDocumentRequests.AddRange(newLkUpdateDocumentRequestJson);
                                    _dbContext.SaveChanges();
                                }
                            }
                        }
                        finally
                        {
                            _dbContext.Database.CloseConnection();
                        }
                    }
            }
            catch (Exception ex)
            {

            }

        }

        private static void LKStudyDirection_SeedData()
        {
            try
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var path = Path.Combine(basePath, "SeedData", "LKStudyDirection_SeedData.json");

                if (!File.Exists(path))
                    throw new Exception($"Seed file not found: {path}");

                var json = File.ReadAllText(path);
                var entities = JsonConvert.DeserializeObject<List<LKStudyDirection>>(json);

                if (entities == null || !entities.Any())
                    return;

                _dbContext.Database.OpenConnection();
                try
                {
                    var existingDict = _dbContext.LKStudyDicration
                        .IgnoreQueryFilters()
                        .ToDictionary(x => x.Id, x => x);

                    foreach (var entity in entities)
                    {
                        if (existingDict.TryGetValue(entity.Id, out var existing))
                        {
                            existing.NameAr = entity.NameAr;
                            existing.NameEn = entity.NameEn;
                        }
                        else
                        {
                            entity.CreatedOn = DateTime.Now;
                            _dbContext.LKStudyDicration.Add(entity);
                        }
                    }

                    _dbContext.SaveChanges();
                }
                finally
                {
                    _dbContext.Database.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Error: {ex.Message}");
                throw;
            }
        }

        private static List<T> SeedEntityLK<T>(string fileName, DbSet<T> dbSet) where T : class
        {
            string path = Path.Combine("SeedData", fileName);

            var json = File.ReadAllText(path);
            var entities = JsonConvert.DeserializeObject<List<T>>(json);

            return entities;
        }

        private static void SeedEntityFromClass<T>(List<T> entities, DbSet<T> dbSet) where T : class
        {
            if (entities == null || !entities.Any())
            {
                Console.WriteLine($"⚠️ No data to seed for {typeof(T).Name}");
                return; // مقصود: لو الليست فاضية منمسحش كل الداتا بالغلط
            }

            var idProp = typeof(T).GetProperty("Id");
            var stateProp = typeof(T).GetProperty("State");
            var createdOnProp = typeof(T).GetProperty("CreatedOn");

            if (idProp == null || stateProp == null || !stateProp.PropertyType.IsEnum)
            {
                Console.WriteLine($"❌ {typeof(T).Name} is missing Id or State (enum) property");
                return;
            }

            var deletedValue = Enum.Parse(stateProp.PropertyType, "Deleted");
            var activeValue = Enum.Parse(stateProp.PropertyType, "NotDeleted");
            int deletedInt = Convert.ToInt32(deletedValue);

            _dbContext.Database.OpenConnection();
            try
            {
                var existingEntities = dbSet.IgnoreQueryFilters().AsTracking().ToList();

                var existingById = existingEntities
                    .Where(e => idProp.GetValue(e) != null)
                    .ToDictionary(e => idProp.GetValue(e)!.ToString()!.ToLower(), e => e);

                // كل الـ Ids الموجودة في الـ JSON
                var jsonKeys = new HashSet<string>(
                    entities.Select(e => idProp.GetValue(e))
                            .Where(v => v != null)
                            .Select(v => v!.ToString()!.ToLower()));

                var newEntities = new List<T>();

                foreach (var entity in entities)
                {
                    var idValue = idProp.GetValue(entity);
                    if (idValue == null) continue;

                    var key = idValue.ToString()!.ToLower();

                    if (existingById.TryGetValue(key, out var existingEntity))
                    {
                        var currentState = stateProp.GetValue(existingEntity);
                        if (currentState != null && Convert.ToInt32(currentState) == deletedInt)
                            stateProp.SetValue(existingEntity, activeValue);
                        continue;
                    }

                    if (createdOnProp != null &&
                        (createdOnProp.PropertyType == typeof(DateTime) ||
                         createdOnProp.PropertyType == typeof(DateTime?)))
                    {
                        createdOnProp.SetValue(entity, DateTime.Now);
                    }

                    newEntities.Add(entity);
                }

                var removedCount = 0;

                if (typeof(T) == typeof(SettingFilter))
                    removedCount = CleanupOrphanFilters(
                        (List<SettingFilter>)(object)entities,
                        (List<SettingFilter>)(object)existingEntities,
                        (DbSet<SettingFilter>)(object)dbSet);
                else if (typeof(T) == typeof(SettingFilterColumn))
                    removedCount = CleanupOrphanColumns(
                        (List<SettingFilterColumn>)(object)entities,
                        (List<SettingFilterColumn>)(object)existingEntities,
                        (DbSet<SettingFilterColumn>)(object)dbSet);

                bool isIntId = idProp.PropertyType == typeof(int) || idProp.PropertyType == typeof(int?);

                if (newEntities.Any())
                {

                    dbSet.AddRange(newEntities);

                    if (isIntId)
                    {
                        var tableName = typeof(T).Name;
                        using var tx = _dbContext.Database.BeginTransaction();
                        _dbContext.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT [{tableName}s] ON");
                        _dbContext.SaveChanges();   // لازم الـ Save يحصل وهي ON
                        _dbContext.Database.ExecuteSqlRaw($"SET IDENTITY_INSERT [{tableName}s] OFF");
                        tx.Commit();
                    }
                    else
                    {
                        _dbContext.SaveChanges();
                    }
                }
                else
                {
                    _dbContext.SaveChanges();
                }

                Console.WriteLine($"✅ {typeof(T).Name}: {newEntities.Count} added, {removedCount} soft-deleted");
                Console.WriteLine("Done");

            }
            finally
            {
                _dbContext.Database.CloseConnection();
            }
        }
        private static void SeedRegularPeriod()
        {
            string entityJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "RegularPeriod_SeedData.json");
            var RegularPeriods = JsonConvert.DeserializeObject<List<_4EPlatform.Domain.Models.SLA.RegularPeriod>>(entityJson);

            if (RegularPeriods != null && RegularPeriods.Any())
            {
                _dbContext.Database.OpenConnection();
                try
                {
                    if (!_dbContext.RegularPeriod.Any())
                    {
                        foreach (var entity in RegularPeriods)
                        {
                            entity.CreatedOn = DateTime.Now;
                            if (entity.SystematicPeriods.Any())
                            {
                                foreach (var sysetem in entity.SystematicPeriods)
                                {
                                    sysetem.CreatedOn = DateTime.Now;
                                }
                            }
                        }

                        _dbContext.RegularPeriod.AddRange(RegularPeriods);
                        _dbContext.SaveChanges();
                    }
                    else
                    {
                        var existingRegularPeriodsJson = _dbContext.RegularPeriod.ToList();
                        var newLRegularPeriodsJson = RegularPeriods
                            .Where(na => !existingRegularPeriodsJson.Any(ea => ea.NameEn == na.NameEn))
                            .ToList();

                        if (newLRegularPeriodsJson.Any())
                        {
                            foreach (var entity in newLRegularPeriodsJson)
                            {
                                entity.CreatedOn = DateTime.Now;
                                if (entity.SystematicPeriods.Any())
                                {
                                    foreach (var sysetem in entity.SystematicPeriods)
                                    {
                                        sysetem.CreatedOn = DateTime.Now;
                                    }
                                }
                            }

                            _dbContext.RegularPeriod.AddRange(newLRegularPeriodsJson);
                            _dbContext.SaveChanges();
                        }
                    }
                }
                finally
                {
                    _dbContext.Database.CloseConnection();
                }
            }
        }

        public static void DeleteSettingFiltersByOrgTypes(params OrgType[] orgTypes)
        {
            if (orgTypes == null || !orgTypes.Any())
                throw new ArgumentException("لازم تحدد OrgType واحد على الأقل");

            try
            {
                _dbContext.Database.OpenConnection();

                using (var transaction = _dbContext.Database.BeginTransaction())
                {
                    try
                    {
                        var filters = _dbContext.SettingFilters
                            .IgnoreQueryFilters()
                            .Include(f => f.Columns)
                            .Where(f => orgTypes.Contains(f.OrgType))
                            .ToList();

                        if (!filters.Any())
                        {
                            Console.WriteLine("⚠️ مفيش بيانات للمسح.");
                            return;
                        }

                        var allColumns = filters.SelectMany(f => f.Columns).ToList();

                        if (allColumns.Any())
                            _dbContext.SettingFilterColumns.RemoveRange(allColumns);

                        _dbContext.SettingFilters.RemoveRange(filters);
                        _dbContext.SaveChanges();
                        transaction.Commit();

                        Console.WriteLine($"✅ اتمسح {filters.Count} Filter و {allColumns.Count} Column");
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            finally
            {
                _dbContext.Database.CloseConnection();
            }
        }

        public static void DeleteSettingFiltersByOrgTypesAndContexted(OrgType orgTypes, SettingFilterContext settingFilterContext)
        {
            if (orgTypes == null)
                throw new ArgumentException("لازم تحدد OrgType واحد على الأقل");

            try
            {
                _dbContext.Database.OpenConnection();

                using (var transaction = _dbContext.Database.BeginTransaction())
                {
                    try
                    {
                        var filters = _dbContext.SettingFilters
                            .IgnoreQueryFilters()
                            .Include(f => f.Columns)
                            .Where(f => f.OrgType == orgTypes && f.SettingFilterContext == settingFilterContext)
                            .ToList();

                        if (!filters.Any())
                        {
                            Console.WriteLine("⚠️ مفيش بيانات للمسح.");
                            return;
                        }

                        var allColumns = filters.SelectMany(f => f.Columns).ToList();

                        if (allColumns.Any())
                            _dbContext.SettingFilterColumns.RemoveRange(allColumns);

                        _dbContext.SettingFilters.RemoveRange(filters);
                        _dbContext.SaveChanges();
                        transaction.Commit();

                        Console.WriteLine($"✅ اتمسح {filters.Count} Filter و {allColumns.Count} Column");
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            finally
            {
                _dbContext.Database.CloseConnection();
            }
        }



        private static string Norm(string? s) => (s ?? "").Trim().ToLower();

        private static int CleanupOrphanFilters(
            List<SettingFilter> jsonFilters,
            List<SettingFilter> existingFilters,
            DbSet<SettingFilter> dbSet)
        {
            if (jsonFilters == null || jsonFilters.Count == 0) return 0;

            string Key(SettingFilter f) =>
                $"{Convert.ToInt32(f.OrgType)}|{Convert.ToInt32(f.SettingFilterContext)}||{Norm(f.SettingName)}";

            var jsonKeys = jsonFilters.Select(Key).ToHashSet();

            var extraKeys = existingFilters
                .Where(f => f.IsSeed)
                .Select(Key)
                .Where(k => !jsonKeys.Contains(k))
                .ToHashSet();

            var toRemove = existingFilters.Where(f => extraKeys.Contains(Key(f))).ToList();

            foreach (var f in toRemove)
                Console.WriteLine($"🗑️ Filter: {f.SettingName} | {f.OrgType}/{f.SettingFilterContext} | IsSeed={f.IsSeed}");

            if (toRemove.Count > 0)
                dbSet.RemoveRange(toRemove);

            return toRemove.Count;
        }
        private static int CleanupOrphanColumns(
            List<SettingFilterColumn> jsonColumns,
            List<SettingFilterColumn> existingColumns,
            DbSet<SettingFilterColumn> dbSet)
        {
            if (jsonColumns == null || jsonColumns.Count == 0) return 0; // حماية من الملف الفاضي

            // SettingFilterId -> "OrgType|Context"
            var filterScopes = _dbContext.SettingFilters
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Select(f => new { f.Id, f.OrgType, f.SettingFilterContext })
                .ToList()
                .ToDictionary(
                    f => f.Id,
                    f => $"{Convert.ToInt32(f.OrgType)}|{Convert.ToInt32(f.SettingFilterContext)}");

            string Key(SettingFilterColumn c) =>
                $"{(filterScopes.TryGetValue(c.SettingFilterId, out var s) ? s : c.SettingFilterId.ToString())}" +
                $"||{Norm(c.NameAr)}|{Norm(c.NameEn)}";

            var jsonKeys = jsonColumns.Select(Key).ToHashSet();

            // 1) مفاتيح الـ Seed الموجودة في الداتا بيز
            var seedKeys = existingColumns
                .Where(c => c.IsSeed)
                .Select(Key)
                .ToHashSet();

            // 2) المفاتيح الزيادة: seed في الداتا بيز ومش في الـ JSON
            var extraKeys = seedKeys.Where(k => !jsonKeys.Contains(k)).ToHashSet();

            // 3) نمسح كل سجل ليه مفتاح من دول (IsSeed true أو false)
            var toRemove = existingColumns.Where(c => extraKeys.Contains(Key(c))).ToList();

            foreach (var c in toRemove)
                Console.WriteLine($"🗑️ Column: {c.NameAr} | {c.NameEn} | Filter={c.SettingFilterId} | IsSeed={c.IsSeed}");

            if (toRemove.Count > 0)
                dbSet.RemoveRange(toRemove);

            return toRemove.Count;
        }
    }
}

