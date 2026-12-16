using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MusicApp.Components;
using MusicApp.Data;
using MusicApp.Services;

namespace MusicApp
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();


            builder.Services.AddDbContextFactory<MusicDbContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("MusicAppConnection")));

            builder.Services.AddScoped<ITrackService, TrackService>();
            builder.Services.AddScoped<IArtistService, ArtistService>();
            builder.Services.AddScoped<IPlaylistService, PlaylistService>();
            builder.Services.AddScoped<IAudioFileService, AudioFileService>();
            builder.Services.AddScoped<PlayerState>();
            builder.Services.AddScoped<ToastService>();

            // аудиофайлы размером до 20 МБ.
            builder.Services.Configure<HubOptions>(options =>
                options.MaximumReceiveMessageSize = AudioFileService.MaxFileSize);

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var dbContextFactory = scope.ServiceProvider
                    .GetRequiredService<IDbContextFactory<MusicDbContext>>();

                await using var dbContext = await dbContextFactory.CreateDbContextAsync();
                await dbContext.Database.MigrateAsync();
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
