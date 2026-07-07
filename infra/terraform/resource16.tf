# Resource 16

resource "aws_instance" "resource_16" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-16"
  }
}
