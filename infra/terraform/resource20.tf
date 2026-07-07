# Resource 20

resource "aws_instance" "resource_20" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-20"
  }
}
