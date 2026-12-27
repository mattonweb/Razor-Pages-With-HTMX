namespace HTMX.Adapter.Customers.Mappers;

using System;
using HTMX.Adapter.Customers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Maps <see cref="Appointment"/> to the Appointments table.
/// </summary>
internal sealed class AppointmentMapper : IEntityTypeConfiguration<Appointment>
{
    /// <summary>
    /// Names the table, indexes when appointments start, makes the version number refuse a save from an out-of-date
    /// form, and ties each appointment to its organization, its contact and the users it names.
    /// </summary>
    /// <param name="builder">The builder for the appointment entity.</param>
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("Appointments");
        builder.HasKey(static appointment => appointment.Id);

        // AUTOINCREMENT, as for users: a deleted appointment's identifier is never given out again.
        builder.Property(static appointment => appointment.Id).UseAutoincrement();

        // The calendar asks for a period and shows it in order of time, so the index holds that order.
        builder.HasIndex(static appointment => new { appointment.StartsAt, appointment.EndsAt, appointment.Id });

        builder.Property(static appointment => appointment.Version).IsConcurrencyToken();

        // Neither the organization nor the contact can be deleted while an appointment names them.
        ReferenceCollectionBuilder<Organization, Appointment> organization =
            builder.HasOne<Organization>().WithMany();
        organization.HasForeignKey(static appointment => appointment.OrganizationId);
        organization.OnDelete(DeleteBehavior.Restrict);

        ReferenceCollectionBuilder<Contact, Appointment> contact = builder.HasOne<Contact>().WithMany();
        contact.HasForeignKey(static appointment => appointment.ContactId);
        contact.OnDelete(DeleteBehavior.Restrict);

        // Nor can a user who owns, created, changed or deleted one.
        UserReferences.Add(builder, static appointment => appointment.OwnerId, DeleteBehavior.Restrict);
        UserReferences.Add(builder, static appointment => appointment.CreatedBy, DeleteBehavior.Restrict);
        UserReferences.Add(builder, static appointment => appointment.LastModifiedBy, DeleteBehavior.Restrict);
        UserReferences.Add(builder, static appointment => appointment.DeletedBy, DeleteBehavior.Restrict);
    }
}
