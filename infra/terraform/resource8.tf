# Resource 8

resource "aws_instance" "resource_8" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-8"
  }
}
