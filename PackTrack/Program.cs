using PackTrack;

AdminAudit adminAudit = new AdminAudit();
WarehouseLogger logger = new WarehouseLogger();
CustomerDisplay customerDisplay = new CustomerDisplay();
PackageBuilder packageBuilder = new PackageBuilder();

List<IObserver> services = new List<IObserver>();
services.Add(adminAudit);
services.Add(logger);
services.Add(customerDisplay);


Package package = packageBuilder.SetId(3131400).
                                 SetStatus(Status.BEHANDLAS).
                                 SetSenderName("Elba Company").
                                 SetObservers(services).
                                 SetReceiverName("Joakim Stört").
                                 Build();
Package package2 = packageBuilder.SetId(6095240).
                                 SetStatus(Status.BEHANDLAS).
                                 SetSenderName("TränaKanonen").
                                 SetObservers(services).
                                 SetReceiverName("Frida Holmsten").
                                 Build();
Package package3 = packageBuilder.SetId(4105999).
                                 SetStatus(Status.BEHANDLAS).
                                 SetSenderName("Ingvar Jublem").
                                 SetObservers(services).
                                 SetReceiverName("Karl Kurtsson").
                                 Build();

package.PackageSent();
package3.PackageDelivered();
package2.PackageSent();