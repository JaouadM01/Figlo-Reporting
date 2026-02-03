using Figlo.Shared.Models;
using Figlo.Shared.Models.WidgetTypes;
using Microsoft.EntityFrameworkCore;

namespace backend.database
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Template> Templates { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Page> Pages { get; set; }
        public DbSet<Widget> Widgets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Widgets as a TPH (table-per-hierarchy) with a string discriminator
            modelBuilder.Entity<Widget>(b =>
            {
                b.OwnsOne(w => w.Position);

                b.HasDiscriminator<string>("WidgetType")
                    .HasValue<Widget>("Widget")
                    // Text widgets
                    .HasValue<TextWidget>(nameof(TextWidget))
                    .HasValue<ClientDataWidget>(nameof(ClientDataWidget))
                    .HasValue<GreetingWidget>(nameof(GreetingWidget))
                    .HasValue<CustomTextWidget>(nameof(CustomTextWidget))
                    .HasValue<PageTitleWidget>(nameof(PageTitleWidget))
                    .HasValue<SectionTitleWidget>(nameof(SectionTitleWidget))
                    // Image widgets
                    .HasValue<ImageWidget>(nameof(ImageWidget))
                    .HasValue<LogoWidget>(nameof(LogoWidget))
                    .HasValue<ImgWidget>(nameof(ImgWidget))
                    // Chart widgets
                    .HasValue<ChartWidget>(nameof(ChartWidget))
                    .HasValue<BudgetOverviewWidget>(nameof(BudgetOverviewWidget))
                    .HasValue<YearlyOverviewWidget>(nameof(YearlyOverviewWidget))
                    .HasValue<YearlyNetWorths>(nameof(YearlyNetWorths))
                    .HasValue<TableYearlyOverview>(nameof(TableYearlyOverview))
                    .HasValue<ForcedPageBreak>(nameof(ForcedPageBreak))
                    .HasValue<ChartPageBreakWidget>(nameof(ChartPageBreakWidget))
                    // Reasoning widgets
                    .HasValue<ReasoningWidget>(nameof(ReasoningWidget))
                    .HasValue<RecommendationWidget>(nameof(RecommendationWidget))
                    // Table of Contents widgets
                    .HasValue<TocWidget>(nameof(TocWidget))
                    .HasValue<TableOfContentsWidget>(nameof(TableOfContentsWidget))
                    // Header and Footer widgets
                    .HasValue<HeaderWidget>(nameof(HeaderWidget))
                    .HasValue<HeaderCompanyLogoWidget>(nameof(HeaderCompanyLogoWidget))
                    .HasValue<FooterWidget>(nameof(FooterWidget))
                    .HasValue<FooterPageNumberWidget>(nameof(FooterPageNumberWidget));
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
