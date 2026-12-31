using Microsoft.Extensions.Logging;
using PuppeteerSharp;
using System.Runtime.InteropServices;

namespace _4EPlatform.Application.Helpers.PdfConverter
{
    public class PuppeteerBrowserService : IAsyncDisposable
    {
        private IBrowser? _browser;
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);
        private readonly ILogger<PuppeteerBrowserService> _logger;

        public PuppeteerBrowserService(ILogger<PuppeteerBrowserService> logger)
        {
            _logger = logger;
        }

        public async Task<IBrowser> GetBrowserAsync()
        {
            // ✅ فحص سريع بدون lock
            if (this._browser?.IsClosed == false && this._browser?.Process?.HasExited == false)
                return this._browser;

            await _lock.WaitAsync();
            try
            {
                // ✅ فحص مزدوج (Double-Check Locking)
                if (this._browser?.IsClosed == false && this._browser?.Process?.HasExited == false)
                    return this._browser;

                // ✅ تنظيف المتصفح القديم
                if (this._browser != null)
                {
                    try
                    {
                        await this._browser.CloseAsync();
                        await this._browser.DisposeAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error disposing old browser instance");
                    }
                    finally
                    {
                        this._browser = null;
                    }
                }

                // ✅ إعدادات الإطلاق الذكية حسب البيئة
                var launchOptions = new LaunchOptions
                {
                    Headless = true,
                    ExecutablePath = GetChromiumPath(),   // ذكاء تحديد المسار
                    Args = GetChromiumArgs()              // Args حسب البيئة
                };

                _logger.LogInformation(
                    "🚀 Launching Chromium on {OS} | Path: {Path}",
                    RuntimeInformation.OSDescription,
                    launchOptions.ExecutablePath);

                this._browser = await Puppeteer.LaunchAsync(launchOptions);

                // ✅ معالج الانفصال المفاجئ
                this._browser.Disconnected += async (_, _) =>
                {
                    _logger.LogWarning("⚠️ Browser disconnected unexpectedly");
                    await _lock.WaitAsync();
                    try
                    {
                        this._browser = null;
                    }
                    finally
                    {
                        _lock.Release();
                    }
                };

                return this._browser;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to launch browser on {OS}", RuntimeInformation.OSDescription);
                throw;
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <summary>
        /// إنشاء صفحة جديدة مع إعدادات أمان
        /// </summary>
        public async Task<IPage> NewPageAsync()
        {
            var browser = await GetBrowserAsync();
            var page = await browser.NewPageAsync();

            // منع تجاوز CSP
            await page.SetBypassCSPAsync(false);

            return page;
        }

        #region Helper Methods

        /// <summary>
        /// تحديد مسار Chromium/Chrome حسب نظام التشغيل
        /// </summary>
        private string GetChromiumPath()
        {
            // 1️⃣ الأولوية للمتغير البيئي (Docker / Linux)
            var envPath = Environment.GetEnvironmentVariable("PUPPETEER_EXECUTABLE_PATH");
            if (!string.IsNullOrEmpty(envPath) && File.Exists(envPath))
            {
                _logger.LogDebug("Using PUPPETEER_EXECUTABLE_PATH: {Path}", envPath);
                return envPath;
            }

            // 2️⃣ Windows
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var paths = new[]
                {
                    @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                    @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
                    @"C:\Program Files\Chromium\Application\chrome.exe",
                    Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        @"Google\Chrome\Application\chrome.exe")
                };

                foreach (var path in paths)
                {
                    if (File.Exists(path))
                    {
                        _logger.LogInformation("✅ Found Chrome on Windows: {Path}", path);
                        return path;
                    }
                }

                throw new FileNotFoundException(
                    "Chrome not found on Windows. Install Chrome or set PUPPETEER_EXECUTABLE_PATH.");
            }

            // 3️⃣ Linux
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                var paths = new[]
                {
                    "/usr/bin/chromium",
                    "/usr/bin/chromium-browser",
                    "/usr/bin/google-chrome",
                    "/usr/bin/google-chrome-stable",
                    "/snap/bin/chromium"
                };

                foreach (var path in paths)
                {
                    if (File.Exists(path))
                    {
                        _logger.LogInformation("✅ Found Chromium on Linux: {Path}", path);
                        return path;
                    }
                }

                throw new FileNotFoundException(
                    "Chromium not found on Linux. Install chromium or set PUPPETEER_EXECUTABLE_PATH.");
            }

            // 4️⃣ macOS
            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                var paths = new[]
                {
                    "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome",
                    "/Applications/Chromium.app/Contents/MacOS/Chromium"
                };

                foreach (var path in paths)
                {
                    if (File.Exists(path))
                    {
                        _logger.LogInformation("✅ Found Chrome on macOS: {Path}", path);
                        return path;
                    }
                }

                throw new FileNotFoundException(
                    "Chrome not found on macOS. Install Chrome or set PUPPETEER_EXECUTABLE_PATH.");
            }

            throw new PlatformNotSupportedException(
                $"Unsupported OS: {RuntimeInformation.OSDescription}");
        }

        /// <summary>
        /// تحديد Args حسب البيئة (بدون --no-sandbox)
        /// </summary>
        /// <summary>
        /// تحديد Args حسب البيئة (مع --no-sandbox للـ Linux Containers)
        /// </summary>
        private string[] GetChromiumArgs()
        {
            var args = new List<string>
            {
                "--disable-gpu",
                "--no-first-run",
                "--disable-background-networking",
                "--disable-sync",
                "--disable-translate",
                "--disable-extensions",
                "--disable-plugins",
                "--disable-default-apps",
                "--mute-audio",

                // ← حماية إضافية بدل الـ sandbox
                "--block-new-web-contents",
                "--disable-remote-fonts",
                "--disable-local-storage",
                "--disable-shared-workers",
                "--disable-webgl",
                "--disable-javascript-harmony-shipping",
            };


            var extraArgsRaw = Environment.GetEnvironmentVariable("PUPPETEER_EXTRA_ARGS");
            if (!string.IsNullOrWhiteSpace(extraArgsRaw))
            {
                var extraArgs = extraArgsRaw.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                args.AddRange(extraArgs);
            }

             
            return args.ToArray();
        }
        /// <summary>
        /// هل التطبيق شغال جوه Docker؟
        /// </summary>
        private static bool IsRunningInDocker()
        {
            // ✅ K3s/Kubernetes detection
            if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("KUBERNETES_SERVICE_HOST")))
                return true;

            // ✅ Docker detection
            if (Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true")
                return true;

            // ✅ dockerenv file
            if (File.Exists("/.dockerenv"))
                return true;

            // ✅ cgroup detection
            try
            {
                var cgroup = File.ReadAllText("/proc/1/cgroup");
                if (cgroup.Contains("docker") || cgroup.Contains("kubepods"))
                    return true;
            }
            catch { }

            return false;
        }
        #endregion

        public async ValueTask DisposeAsync()
        {
            if (this._browser != null)
            {
                try
                {
                    await this._browser.CloseAsync();
                    await this._browser.DisposeAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error disposing browser");
                }
                finally
                {
                    this._browser = null;
                    _lock.Dispose();
                }
            }
        }
    }
}