using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SportHub.Repository.Model;

public partial class DBContext : DbContext
{
    public DBContext(DbContextOptions<DBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admin { get; set; }

    public virtual DbSet<Client> Client { get; set; }

    public virtual DbSet<Config> Config { get; set; }

    public virtual DbSet<League> League { get; set; }

    public virtual DbSet<Match> Match { get; set; }

    public virtual DbSet<Order> Order { get; set; }

    public virtual DbSet<OrderLeg> OrderLeg { get; set; }

    public virtual DbSet<Platform> Platform { get; set; }

    public virtual DbSet<Task> Task { get; set; }

    public virtual DbSet<Team> Team { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Admin_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Alias)
                .HasMaxLength(256)
                .HasComment("别名");
            entity.Property(e => e.GoogleAuthSecret)
                .HasMaxLength(256)
                .HasComment("谷歌授权码,关键操作使用");
            entity.Property(e => e.HostWhiteList).HasComment("访问ip白名单");
            entity.Property(e => e.LoginName)
                .HasMaxLength(256)
                .HasComment("登录名");
            entity.Property(e => e.Password)
                .HasMaxLength(256)
                .HasComment("密码");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Client_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Cpu)
                .HasPrecision(19, 4)
                .HasComment("cpu");
            entity.Property(e => e.CurrentTaskId).HasComment("当前任务编号");
            entity.Property(e => e.HostName)
                .HasMaxLength(256)
                .HasComment("机器名");
            entity.Property(e => e.Memory)
                .HasPrecision(19, 4)
                .HasComment("内存");
            entity.Property(e => e.Version)
                .HasMaxLength(256)
                .HasComment("版本号");
        });

        modelBuilder.Entity<Config>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Config_pkey");

            entity.HasIndex(e => e.ConfigCode, "idx_config_code");

            entity.HasIndex(e => e.GlobalHash, "idx_config_globalhash");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ConfigCode).HasComment("配置类型");
            entity.Property(e => e.DataCode).HasComment("数据类型");
            entity.Property(e => e.GlobalHash).HasComment("全局hash健");
            entity.Property(e => e.Sort).HasComment("排序号");
            entity.Property(e => e.Value)
                .HasMaxLength(256)
                .HasComment("值");
        });

        modelBuilder.Entity<League>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("StandardLeagues_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AreaCode).HasComment("	0:International\r\n1:Europe\r\n2: America\r\n3: Asia\r\n4: Oceania\r\n5: Africa");
            entity.Property(e => e.Color)
                .HasMaxLength(256)
                .HasComment("颜色");
            entity.Property(e => e.Country)
                .HasMaxLength(256)
                .HasComment("国家");
            entity.Property(e => e.CountryCode).HasComment("国家编码");
            entity.Property(e => e.CountryLogo)
                .HasMaxLength(256)
                .HasComment("国家图片");
            entity.Property(e => e.CurrentRound).HasComment("当前轮数");
            entity.Property(e => e.LeagueCode).HasComment("1: League\r\n2: Cup");
            entity.Property(e => e.Logo)
                .HasMaxLength(256)
                .HasComment("图片");
            entity.Property(e => e.Name)
                .HasMaxLength(256)
                .HasComment("名字");
            entity.Property(e => e.ShortName)
                .HasMaxLength(256)
                .HasComment("短名字");
            entity.Property(e => e.SubLeagueName)
                .HasMaxLength(256)
                .HasComment("子联赛名字");
            entity.Property(e => e.TotalRound).HasComment("总轮数");
        });

        modelBuilder.Entity<Match>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Match_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LeagueId).HasComment("联盟编号");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("BetOrders_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ActualPayout)
                .HasPrecision(19, 4)
                .HasComment("实际结算派彩金额");
            entity.Property(e => e.LegCount).HasComment("总关数");
            entity.Property(e => e.Odds)
                .HasPrecision(19, 4)
                .HasComment("理论总赔率（各腿赔率连乘）");
            entity.Property(e => e.OrderCode).HasComment("订单类型");
            entity.Property(e => e.OrderSettleCode).HasComment("订单结算状态");
            entity.Property(e => e.PotentialPayout)
                .HasPrecision(19, 4)
                .HasComment("最高理论派彩金额（本金 * 总赔率)");
            entity.Property(e => e.SourceNo)
                .HasMaxLength(256)
                .HasComment("源订单号");
            entity.Property(e => e.Stake)
                .HasPrecision(19, 4)
                .HasComment("下注总数");
        });

        modelBuilder.Entity<OrderLeg>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("BetLegs_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AwayTeamId).HasComment("客队团队编号");
            entity.Property(e => e.BetOdds)
                .HasPrecision(19, 4)
                .HasComment("该腿下单时的原始赔率");
            entity.Property(e => e.Describe).HasComment("描述");
            entity.Property(e => e.HandicapValue)
                .HasMaxLength(256)
                .HasComment("盘口数值（如大小球 1.25, 1.5, 1.75 等；独赢为空）");
            entity.Property(e => e.HomeTeamId).HasComment("主队团队编号");
            entity.Property(e => e.LeagueId).HasComment("联盟编号");
            entity.Property(e => e.LegIndex).HasComment("串关中的第几场比赛序号");
            entity.Property(e => e.LegSettleCode).HasComment("结算状态（PENDING:待定, WON:全赢, HALF_WON:赢一半, PUSH:走水, HALF_LOST:输一半, LOST:全输）");
            entity.Property(e => e.MarketCode).HasComment("玩法类型（ASIAN_HANDICAP:让球, OVER_UNDER:大小球, MONEYLINE_1X2:独赢）");
            entity.Property(e => e.MatchId).HasComment("比赛编号");
            entity.Property(e => e.MatchTime).HasComment("比赛开始时间");
            entity.Property(e => e.PeriodCode).HasComment("比赛阶段（FULL_TIME:全场, HALF_TIME:上半场）");
            entity.Property(e => e.SelectionCode).HasComment("投注选项（如 Under, Over, HOME, AWAY, DRAW 等）");
            entity.Property(e => e.SettledOdds)
                .HasPrecision(19, 4)
                .HasComment("实际结算有效赔率（全赢为原始赔率，赢一半为折算赔率，走水为1.0等）");
            entity.Property(e => e.SourceNo).HasComment("源编号");
        });

        modelBuilder.Entity<Platform>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Platform_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Alias)
                .HasMaxLength(256)
                .HasComment("别名");
            entity.Property(e => e.Keyword)
                .HasMaxLength(256)
                .HasComment("关键词");
            entity.Property(e => e.Password)
                .HasMaxLength(256)
                .HasComment("密码");
            entity.Property(e => e.PlatformCode).HasComment("平台类型");
            entity.Property(e => e.SiteLink)
                .HasMaxLength(256)
                .HasComment("网站链接");
            entity.Property(e => e.UserName)
                .HasMaxLength(256)
                .HasComment("用户名");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Task_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ClientId).HasComment("客户端编号");
            entity.Property(e => e.OrderId).HasComment("订单编号");
            entity.Property(e => e.OrderLegIdList).HasComment("订单腿编号");
            entity.Property(e => e.PlatformId).HasComment("目标平台编号");
            entity.Property(e => e.Ratio)
                .HasPrecision(19, 4)
                .HasComment("倍数,,如果方向则选择负数");
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("StandardTeams_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Address)
                .HasMaxLength(256)
                .HasComment("地址");
            entity.Property(e => e.Area)
                .HasMaxLength(256)
                .HasComment("区域");
            entity.Property(e => e.Capacity).HasComment("容量");
            entity.Property(e => e.Coach)
                .HasMaxLength(256)
                .HasComment("教练");
            entity.Property(e => e.CountryLogo)
                .HasMaxLength(256)
                .HasComment("国家图片,只有国家队才有");
            entity.Property(e => e.FoundingDate)
                .HasMaxLength(256)
                .HasComment("成立日期");
            entity.Property(e => e.Logo).HasMaxLength(256);
            entity.Property(e => e.Name)
                .HasMaxLength(256)
                .HasComment("名称");
            entity.Property(e => e.Venue)
                .HasMaxLength(256)
                .HasComment("主场名称");
            entity.Property(e => e.Website)
                .HasMaxLength(256)
                .HasComment("网站");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
