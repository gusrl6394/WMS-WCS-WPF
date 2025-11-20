using Microsoft.EntityFrameworkCore;
using System;
using Web.DTO;

namespace Web.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Command> Commands { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Job>(entity =>
            {
                // 1. 테이블명 매핑 (소문자)
                entity.ToTable("jobs");

                // 2. 기본키 설정
                entity.HasKey(e => e.Id);

                // 3. 컬럼명 매핑 (C# 대문자 프로퍼티 <-> DB 소문자 컬럼)
                entity.Property(e => e.Id).HasColumnName("id");

                // 만약 DB 컬럼이 pallet_id 라면 "pallet_id"로 수정하세요.
                entity.Property(e => e.PalletId).HasColumnName("palletid");

                entity.Property(e => e.Station).HasColumnName("station");
                entity.Property(e => e.State).HasColumnName("state");

                // created_at 이라면 "created_at"으로 수정
                entity.Property(e => e.CreatedAt).HasColumnName("createdat");
                entity.Property(e => e.UpdatedAt).HasColumnName("updatedat");
                entity.Property(e => e.CallbackUrl).HasColumnName("callbackurl");
            });

            modelBuilder.Entity<Command>(entity =>
            {
                entity.ToTable("commands"); // 테이블명
                entity.HasKey(e => e.Id);

                // 컬럼 매핑 (PostgreSQL 스타일: 소문자 + 언더스코어)
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.JobId).HasColumnName("jobid");
                entity.Property(e => e.DeviceCode).HasColumnName("devicecode");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.Args).HasColumnName("args"); // text 타입
                entity.Property(e => e.RequestId).HasColumnName("requestid");
                entity.Property(e => e.State).HasColumnName("state");
                entity.Property(e => e.CreatedAt).HasColumnName("createdat");
                entity.Property(e => e.CompletedAt).HasColumnName("completedat");
                entity.Property(e => e.Note).HasColumnName("note");

                // 관계 설정: Job이 삭제되면 Command의 JobId는 null 처리 (로그 보존)
                entity.HasOne(c => c.Job)
                      .WithMany()
                      .HasForeignKey(c => c.JobId)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
