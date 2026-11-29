using System;
using System.ComponentModel.DataAnnotations;

namespace CalendarOfEvent_Kelompok5.Models
{
    /// <summary>
    /// Base class abstrak untuk seluruh item agenda/jadwal (Inheritance & Polymorphism).
    /// </summary>
    public abstract class AgendaBase
    {
        [Key]
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Menampilkan label tipe agenda (dapat di-override oleh class turunan).
        /// </summary>
        public virtual string GetLabelTipe() => "Agenda Umum";

        /// <summary>
        /// Menampilkan ringkasan informasi agenda (wajib di-override oleh class turunan).
        /// </summary>
        public abstract string GetRingkasan();
    }
}
